
void FUN_1801cd260(longlong param_1,undefined8 param_2,longlong param_3,undefined8 param_4,
                  undefined8 param_5)

{
  longlong lVar1;
  longlong lVar2;
  
  if (param_3 < 0x21) {
    FUN_1801cc260(param_1,param_2,param_5,0);
    return;
  }
  lVar1 = (param_3 + 1) / 2;
  lVar2 = FUN_1801d5b60(param_4);
  if (lVar2 < lVar1) {
    FUN_1801cd260(param_1,param_1 + lVar1 * 8,lVar1,param_4,param_5);
    param_3 = param_3 - lVar1;
    FUN_1801cd260(param_1 + lVar1 * 8,param_2,param_3,param_4,param_5);
  }
  else {
    FUN_1801cb070(param_1);
    param_3 = param_3 - lVar1;
    FUN_1801cb070(param_1 + lVar1 * 8,param_2,param_3,param_4,param_5);
  }
  FUN_1801cad50(param_1,param_1 + lVar1 * 8,param_2,lVar1,param_3,param_4,param_5);
  return;
}

