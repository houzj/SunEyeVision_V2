
void FUN_18071cec0(longlong param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,undefined8 param_6)

{
  longlong lVar1;
  longlong lVar2;
  
  for (; param_4 * 2 <= param_5; param_5 = param_5 + param_4 * -2) {
    lVar1 = param_1 + param_4 * 8;
    lVar2 = lVar1 + param_4 * 8;
    param_3 = FUN_18071e440(param_1,lVar1,lVar1,lVar2,param_3,param_6);
    param_1 = lVar2;
  }
  if (param_5 <= param_4) {
    memmove(param_3,param_1,param_2 - param_1 & 0xfffffffffffffff8);
    return;
  }
  lVar1 = param_1 + param_4 * 8;
  FUN_18071e440(param_1,lVar1,lVar1,param_2,param_3,param_6);
  return;
}

