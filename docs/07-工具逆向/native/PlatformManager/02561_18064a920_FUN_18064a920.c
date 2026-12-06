
short * FUN_18064a920(longlong *param_1,short *param_2,short *param_3)

{
  longlong *plVar1;
  longlong lVar2;
  undefined *puStackX_20;
  undefined4 uStack_b8;
  undefined2 uStack_b4;
  undefined4 uStack_b0;
  undefined4 uStack_ac;
  undefined2 uStack_a8;
  undefined4 *puStack_a0;
  longlong *plStack_98;
  undefined4 uStack_90;
  undefined *apuStack_88 [3];
  longlong lStack_70;
  longlong lStack_68;
  undefined4 *puStack_60;
  longlong *plStack_58;
  undefined1 auStack_50 [8];
  undefined *apuStack_48 [3];
  undefined8 uStack_30;
  
  uStack_30 = 0xfffffffffffffffe;
  lVar2 = (longlong)param_2 - *param_1 >> 1;
  *param_1 = *param_1 + lVar2 * 2;
  param_1[1] = param_1[1] - lVar2;
  switch((int)param_1[0xb]) {
  default:
    uStack_b8 = 0;
    uStack_b4 = 0x20;
    uStack_b0 = 0;
    uStack_ac = 0xffffffff;
    uStack_a8 = 0;
    uStack_90 = (undefined4)param_1[0xb];
    puStack_a0 = &uStack_b8;
    plStack_98 = param_1;
    if (((param_2 == param_3) ||
        (param_2 = (short *)FUN_18064b370(param_2,param_3,&puStack_a0), param_2 == param_3)) ||
       (*param_2 != 0x7d)) {
      puStackX_20 = &UNK_1807ca010;
      __0exception_std__QEAA_AEBQEBD_Z(apuStack_88,&puStackX_20);
      apuStack_88[0] = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_48,apuStack_88);
      apuStack_48[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_48,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(apuStack_88);
    }
    lVar2 = (longlong)param_2 - *param_1 >> 1;
    *param_1 = *param_1 + lVar2 * 2;
    param_1[1] = param_1[1] - lVar2;
    lStack_70 = param_1[3];
    lStack_68 = param_1[6];
    puStack_60 = &uStack_b8;
    plStack_58 = param_1;
    plVar1 = (longlong *)FUN_18064b0f0(auStack_50,&lStack_70,param_1 + 9);
    param_1[3] = *plVar1;
    break;
  case 0xd:
    (*(code *)param_1[10])(param_1[9],param_1);
    param_2 = (short *)*param_1;
  }
  return param_2;
}

