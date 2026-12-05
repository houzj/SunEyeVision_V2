
void FUN_1801948e0(undefined8 param_1,undefined8 *param_2,longlong param_3,longlong param_4)

{
  undefined8 *puVar1;
  
  puVar1 = param_2;
  if ((param_4 == 0) || (param_3 != 0)) {
    if (param_4 != param_3) {
      puVar1 = (undefined8 *)FUN_18016b040(param_2,param_4);
      FUN_18016aad0(param_2,puVar1);
      if ((param_3 == 0) && (param_2 != (undefined8 *)0x0)) {
        (**(code **)*param_2)(param_2,1);
      }
    }
  }
  else {
    FUN_180006920(param_4);
  }
  FUN_1801687d0(param_1,puVar1);
  return;
}

