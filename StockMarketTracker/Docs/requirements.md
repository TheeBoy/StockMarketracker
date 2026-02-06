# Stock Market Tracker – Requirements Specification

## 1. Introduction
The Stock Market Tracker is a software application designed to monitor real-time and historical stock market data.  
The system allows users to search for stocks, view prices, track changes, and analyze basic market trends.

## 2. Purpose
The purpose of this application is to provide users with accurate and up-to-date stock market information in a simple and user-friendly interface.  
The system is intended for students, investors, and individuals interested in understanding stock market movements.

## 3. Scope
The Stock Market Tracker will:
- Display real-time stock prices
- Show daily price changes
- Allow users to search for stocks by symbol or company name
- Store and display historical stock data
- Present market data in a clear and readable format

## 4. Functional Requirements

### 4.1 User Requirements
- Users shall be able to search for a stock using a ticker symbol or company name.
- Users shall be able to view current stock prices.
- Users shall be able to see daily price changes (increase or decrease).
- Users shall be able to view historical price data.
- Users shall be able to refresh stock data manually.

### 4.2 System Requirements
- The system shall fetch stock data from an external stock market API.
- The system shall process and display stock data in real time.
- The system shall store selected stock data locally for analysis.
- The system shall handle invalid or unavailable stock symbols gracefully.

## 5. Non-Functional Requirements
- The application shall be easy to use and intuitive.
- The system shall respond to user requests within a reasonable time.
- The application shall be reliable and handle API errors properly.
- The system shall be scalable to support additional features in the future.
- The application shall follow secure coding practices.

## 6. Constraints
- The system depends on the availability of a third-party stock market API.
- Internet connectivity is required for real-time data retrieval.
- The application is developed using C# and Visual Studio.

## 7. Assumptions
- Users have basic knowledge of stock market concepts.
- The stock market API provides accurate and up-to-date information.
