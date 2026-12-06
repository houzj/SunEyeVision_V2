
undefined8 * FUN_18015a8a0(undefined8 *param_1,undefined8 param_2,undefined4 *param_3)

{
  void *pvVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 local_58 [16];
  undefined8 local_48;
  undefined8 local_40;
  undefined1 local_38 [16];
  undefined8 local_28;
  undefined8 local_20;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  pvVar1 = operator_new(0x90);
  if (pvVar1 != (void *)0x0) {
    local_40 = 0xf;
    local_48 = 0;
    local_58[0] = 0;
    FUN_180006300(local_58,&DAT_180224c3c,-(DAT_180224c3c != '\0') & 2);
    local_20 = 0xf;
    local_28 = 0;
    local_38[0] = 0;
    FUN_18001f540(local_38,param_2);
    uVar2 = FUN_18015a770(pvVar1,local_38,*param_3,local_58,uVar3,uVar4);
  }
  *param_1 = uVar2;
  return param_1;
}

