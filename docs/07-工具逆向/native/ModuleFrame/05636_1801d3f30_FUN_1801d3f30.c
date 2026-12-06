
undefined8 *
FUN_1801d3f30(undefined8 param_1,undefined8 *param_2,undefined8 *param_3,undefined1 param_4)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined4 uVar4;
  undefined8 *local_18;
  undefined8 uStack_10;
  
  lVar3 = 0;
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180006300(param_2,&DAT_18020ca24,1,param_4,0,0xfffffffffffffffe);
  uVar4 = 1;
  local_18 = param_3;
  if (0xf < (ulonglong)param_3[3]) {
    local_18 = (undefined8 *)*param_3;
  }
  uStack_10 = param_3[2];
  FUN_1801af110(&local_18,param_2);
  puVar1 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar1 = (undefined8 *)*param_2;
  }
  puVar2 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puVar2 = (undefined8 *)*param_2;
  }
  if ((undefined1 *)(param_2[2] + (longlong)puVar1) != (undefined1 *)0x0) {
    lVar3 = (param_2[2] + (longlong)puVar1) - (longlong)puVar2;
  }
  FUN_180191cf0(param_2,lVar3,1,0x22,uVar4);
  return param_2;
}

