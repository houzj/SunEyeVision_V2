
void FUN_18064bb00(longlong *param_1,short *param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined *puStackX_18;
  short *psStack_60;
  ulonglong uStack_58;
  undefined *apuStack_50 [3];
  undefined *apuStack_38 [4];
  
  if (param_2 == (short *)0x0) {
    puStackX_18 = &UNK_1807ca100;
    __0exception_std__QEAA_AEBQEBD_Z(apuStack_50,&puStackX_18,param_3,param_4,0xfffffffffffffffe);
    apuStack_50[0] = &UNK_1807c9090;
    __0exception_std__QEAA_AEBV01__Z(apuStack_38,apuStack_50);
    apuStack_38[0] = &UNK_1807c9090;
    func_0x0001807464e2(apuStack_38,&UNK_18084e0d0);
    __1exception_std__UEAA_XZ(apuStack_50);
  }
  if (*param_2 == 0) {
    uVar5 = 0;
  }
  else {
    uVar5 = 0xffffffffffffffff;
    do {
      uVar5 = uVar5 + 1;
    } while (param_2[uVar5] != 0);
  }
  lVar3 = param_1[2];
  if (lVar3 == 0) {
    puVar4 = (undefined8 *)*param_1;
    lVar3 = puVar4[2];
    uVar1 = lVar3 + uVar5;
    if ((ulonglong)puVar4[3] < uVar1) {
      (**(code **)*puVar4)(puVar4,uVar1);
    }
    puVar4[2] = uVar1;
    memmove(puVar4[1] + lVar3 * 2,param_2,((longlong)(uVar5 * 2) >> 1) * 2);
  }
  else {
    uVar2 = *(uint *)(lVar3 + 0xc);
    uStack_58 = uVar5;
    if ((-1 < (int)uVar2) && (uVar2 < uVar5)) {
      uStack_58 = (ulonglong)uVar2;
    }
    psStack_60 = param_2;
    FUN_18064de50(param_1,lVar3,&psStack_60);
  }
  return;
}

