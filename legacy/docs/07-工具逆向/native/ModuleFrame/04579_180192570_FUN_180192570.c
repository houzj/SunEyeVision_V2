
void FUN_180192570(undefined8 *param_1,undefined1 param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  
  puVar1 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar1 = (undefined8 *)*param_1;
  }
  lVar2 = param_1[2] + (longlong)puVar1;
  puVar1 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar1 = (undefined8 *)*param_1;
  }
  if (lVar2 != 0) {
    lVar2 = lVar2 - (longlong)puVar1;
  }
  FUN_180191cf0(param_1,lVar2,1,param_2);
  return;
}

