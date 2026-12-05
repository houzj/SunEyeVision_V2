
longlong * FUN_18064b770(longlong *param_1,longlong *param_2,undefined8 *param_3,undefined8 param_4)

{
  ulonglong uVar1;
  char cVar2;
  uint uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong lVar6;
  undefined *puStackX_20;
  undefined *puStack_80;
  ulonglong uStack_78;
  undefined *puStack_68;
  ulonglong uStack_60;
  undefined *apuStack_48 [4];
  
  if (param_1[2] == 0) {
    puStack_68 = (undefined *)*param_3;
    lVar6 = param_3[1];
    puVar4 = (undefined8 *)*param_1;
    lVar5 = puVar4[2];
    uVar1 = lVar6 + lVar5;
    uStack_60 = lVar6;
    if ((ulonglong)puVar4[3] < uVar1) {
      (**(code **)*puVar4)(puVar4,uVar1,param_3,param_4,0xfffffffffffffffe);
    }
    puVar4[2] = uVar1;
    memmove(puVar4[1] + lVar5 * 2,puStack_68,(lVar6 * 2 >> 1) * 2);
  }
  else {
    cVar2 = *(char *)(param_1[2] + 0x11);
    if ((cVar2 != '\0') && (cVar2 != 's')) {
      puStackX_20 = &UNK_1807c90b8;
      __0exception_std__QEAA_AEBQEBD_Z(&puStack_68,&puStackX_20);
      puStack_68 = &UNK_1807c9090;
      __0exception_std__QEAA_AEBV01__Z(apuStack_48,&puStack_68);
      apuStack_48[0] = &UNK_1807c9090;
      func_0x0001807464e2(apuStack_48,&UNK_18084e0d0);
      __1exception_std__UEAA_XZ(&puStack_68);
    }
    puStack_80 = (undefined *)*param_3;
    uStack_60 = param_3[1];
    uVar3 = *(uint *)(param_1[2] + 0xc);
    uStack_78 = uStack_60;
    if ((-1 < (int)uVar3) && (uVar3 < uStack_60)) {
      uStack_78 = (ulonglong)uVar3;
    }
    puStack_68 = puStack_80;
    FUN_18064de50(param_1,param_1[2],&puStack_80);
  }
  *param_2 = *param_1;
  return param_2;
}

