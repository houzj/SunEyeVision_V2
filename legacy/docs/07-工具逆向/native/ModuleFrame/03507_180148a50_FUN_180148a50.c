
undefined8 *
FUN_180148a50(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  void *pvVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 local_28 [16];
  undefined8 local_18;
  undefined8 local_10;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  pvVar1 = operator_new(0x90);
  if (pvVar1 != (void *)0x0) {
    local_10 = 0xf;
    local_18 = 0;
    local_28[0] = 0;
    FUN_180006300(local_28,&DAT_180224c3c,-(DAT_180224c3c != '\0') & 2,param_4,uVar3,uVar4);
    uVar2 = FUN_180148850(pvVar1);
  }
  *param_1 = uVar2;
  return param_1;
}

