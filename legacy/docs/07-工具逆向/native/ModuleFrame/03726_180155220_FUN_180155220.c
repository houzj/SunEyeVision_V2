
undefined8 *
FUN_180155220(undefined8 *param_1,undefined8 param_2,undefined4 *param_3,undefined8 param_4)

{
  void *pvVar1;
  undefined8 uVar2;
  undefined4 uVar3;
  undefined8 uVar4;
  undefined1 local_60 [16];
  undefined8 local_50;
  undefined8 local_48;
  undefined1 local_40 [16];
  undefined8 local_30;
  undefined8 local_28;
  
  uVar4 = 0xfffffffffffffffe;
  uVar2 = 0;
  uVar3 = 0;
  pvVar1 = operator_new(0x90);
  if (pvVar1 != (void *)0x0) {
    local_48 = 0xf;
    local_50 = 0;
    local_60[0] = 0;
    FUN_180006470(local_60,param_4,0,0xffffffffffffffff,uVar3,uVar4,local_60);
    local_28 = 0xf;
    local_30 = 0;
    local_40[0] = 0;
    FUN_180006470(local_40,param_2,0,0xffffffffffffffff);
    uVar2 = FUN_18015a770(pvVar1,local_40,*param_3,local_60);
  }
  *param_1 = uVar2;
  return param_1;
}

