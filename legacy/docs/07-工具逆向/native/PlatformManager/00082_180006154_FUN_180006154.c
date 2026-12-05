
undefined8 FUN_180006154(uint *param_1,undefined1 *param_2,uint *param_3)

{
  undefined1 uVar1;
  undefined8 uVar2;
  uint uVar3;
  uint auStackX_20 [2];
  
  uVar2 = func_0x000180006c3c(param_1,auStackX_20);
  if ((int)uVar2 == 0) {
    if (*param_3 < auStackX_20[0]) {
      *param_3 = auStackX_20[0];
      uVar2 = 6;
    }
    else {
      *param_2 = 0x17;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                 (uint)((int)((ulonglong)*param_1 / 10) +
                                                       (int)(((ulonglong)*param_1 / 10) / 10) * -10)
                                                + lRam0000000180852550));
      param_2[2] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(*param_1 % 10) + lRam0000000180852550))
      ;
      param_2[3] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                 (uint)((int)((ulonglong)param_1[1] / 10) +
                                                       (int)(((ulonglong)param_1[1] / 10) / 10) *
                                                       -10) + lRam0000000180852550));
      param_2[4] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[1] % 10) + lRam0000000180852550
                                                ));
      param_2[5] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                 (uint)((int)((ulonglong)param_1[2] / 10) +
                                                       (int)(((ulonglong)param_1[2] / 10) / 10) *
                                                       -10) + lRam0000000180852550));
      param_2[6] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[2] % 10) + lRam0000000180852550
                                                ));
      param_2[7] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                 (uint)((int)((ulonglong)param_1[3] / 10) +
                                                       (int)(((ulonglong)param_1[3] / 10) / 10) *
                                                       -10) + lRam0000000180852550));
      param_2[8] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[3] % 10) + lRam0000000180852550
                                                ));
      param_2[9] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                 (uint)((int)((ulonglong)param_1[4] / 10) +
                                                       (int)(((ulonglong)param_1[4] / 10) / 10) *
                                                       -10) + lRam0000000180852550));
      param_2[10] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[4] % 10) + lRam0000000180852550
                                                ));
      param_2[0xb] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                 (uint)((int)((ulonglong)param_1[5] / 10) +
                                                       (int)(((ulonglong)param_1[5] / 10) / 10) *
                                                       -10) + lRam0000000180852550));
      param_2[0xc] = uVar1;
      uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[5] % 10) + lRam0000000180852550
                                                ));
      param_2[0xd] = uVar1;
      if ((param_1[8] == 0) && (param_1[7] == 0)) {
        uVar1 = func_0x000180006654(0x5a);
        uVar3 = 0xf;
        param_2[0xe] = uVar1;
      }
      else {
        uVar1 = func_0x000180006654((-(param_1[6] != 0) & 2U) + 0x2b);
        param_2[0xe] = uVar1;
        uVar1 = func_0x000180006654((int)*(char *)((ulonglong)
                                                   (uint)((int)((ulonglong)param_1[7] / 10) +
                                                         (int)(((ulonglong)param_1[7] / 10) / 10) *
                                                         -10) + lRam0000000180852550));
        param_2[0xf] = uVar1;
        uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[7] % 10) +
                                                  lRam0000000180852550));
        param_2[0x10] = uVar1;
        uVar1 = func_0x000180006654((int)*(char *)((ulonglong)((param_1[8] / 10) % 10) +
                                                  lRam0000000180852550));
        param_2[0x11] = uVar1;
        uVar1 = func_0x000180006654((int)*(char *)((ulonglong)(param_1[8] % 10) +
                                                  lRam0000000180852550));
        uVar3 = 0x13;
        param_2[0x12] = uVar1;
      }
      param_2[1] = (char)uVar3 + -2;
      *param_3 = uVar3;
      uVar2 = 0;
    }
  }
  return uVar2;
}

