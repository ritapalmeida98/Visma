#!/bin/sh
echo "Waiting for Kafka to be ready..."
while ! nc -z kafka 29092; do
  sleep 1
done

echo "Kafka is ready, creating topic..."
kafka-topics --bootstrap-server kafka:29092 --create --if-not-exists \
  --topic demo-topic --partitions 1 --replication-factor 1

echo "Topic demo-topic is ready!"
