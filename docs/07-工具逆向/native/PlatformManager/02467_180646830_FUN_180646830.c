
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180646830(int param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  char cVar2;
  undefined1 auStack_98 [32];
  undefined8 uStack_78;
  undefined *puStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 *puStack_50;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined8 uStack_40;
  undefined *apuStack_38 [2];
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (param_1 < 100) {
    if (param_1 < 10) {
      if (param_1 < 0) {
        puStack_68 = (undefined *)CONCAT44(puStack_68._4_4_,param_1);
        uStack_58 = uRam0000000180858d58;
        uVar1 = uStack_58;
        puStack_50 = apuStack_38;
        apuStack_38[0] = puStack_68;
        uStack_58._0_4_ = (undefined4)uRam0000000180858d58;
        uStack_58._4_4_ = (undefined4)((ulonglong)uRam0000000180858d58 >> 0x20);
        uStack_48 = (undefined4)uStack_58;
        uStack_44 = uStack_58._4_4_;
        puStack_68 = &UNK_1807e4380;
        uStack_60 = 5;
        uStack_78 = 0;
        uStack_58 = uVar1;
        uStack_40 = (undefined **)puStack_50;
        FUN_1805843b0(&uStack_58,0x807e4380,&puStack_68,&uStack_48);
        goto code_r0x0001806469c0;
      }
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
      cVar2 = (char)param_1 + '0';
      *(undefined1 *)(param_2[2] + param_2[1]) = 0x30;
      param_2[2] = param_2[2] + 1;
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
    }
    else {
      cVar2 = (char)(param_1 / 10);
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
      }
      *(char *)(param_2[2] + param_2[1]) = cVar2 + '0';
      param_2[2] = param_2[2] + 1;
      cVar2 = (char)param_1 + cVar2 * -10 + '0';
      if ((ulonglong)param_2[3] < param_2[2] + 1) {
        (**(code **)*param_2)(param_2);
        *(char *)(param_2[2] + param_2[1]) = cVar2;
        param_2[2] = param_2[2] + 1;
        goto code_r0x0001806469c0;
      }
    }
    *(char *)(param_2[2] + param_2[1]) = cVar2;
    param_2[2] = param_2[2] + 1;
  }
  else {
    FUN_180646770();
  }
code_r0x0001806469c0:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_98);
  return;
}

