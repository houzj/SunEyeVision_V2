
void FUN_180199930(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  
  cVar1 = FUN_180191e60(param_3);
  if (cVar1 == '\0') {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"\"GetMapData\"","Field is not a map field.")
    ;
  }
  FUN_180194e30(param_1,param_2,param_3);
  return;
}

