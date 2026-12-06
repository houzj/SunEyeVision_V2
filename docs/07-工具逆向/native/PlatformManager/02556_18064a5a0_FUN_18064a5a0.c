
void FUN_18064a5a0(longlong *param_1,short *param_2,short *param_3,undefined8 param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  short *psVar5;
  short *psVar6;
  longlong lVar7;
  undefined *puStackX_18;
  longlong lStackX_20;
  undefined8 uVar8;
  undefined *apuStack_80 [3];
  undefined *apuStack_68 [5];
  
  uVar8 = 0xfffffffffffffffe;
  psVar6 = param_2;
  while( true ) {
    while( true ) {
      if (param_2 == param_3) {
        FUN_18064a7d0(*param_1,psVar6,param_3,param_4,uVar8);
        return;
      }
      if (*param_2 == 0x7d) break;
      param_2 = param_2 + 1;
    }
    psVar5 = param_2 + 1;
    if ((psVar5 == param_3) || (*psVar5 != 0x7d)) break;
    lVar2 = *param_1;
    lVar4 = (longlong)psVar5 - (longlong)psVar6 >> 1;
    puVar3 = *(undefined8 **)(lVar2 + 0x18);
    lVar7 = puVar3[2];
    uVar1 = lVar7 + lVar4;
    if ((ulonglong)puVar3[3] < uVar1) {
      (**(code **)*puVar3)(puVar3,uVar1);
    }
    puVar3[2] = uVar1;
    lVar7 = puVar3[1] + lVar7 * 2;
    if (lVar4 != 0) {
      memmove(lVar7,psVar6,lVar4 * 2);
      lVar7 = lVar7 + lVar4 * 2;
    }
    *(undefined8 **)(lVar2 + 0x18) = puVar3;
    param_2 = param_2 + 2;
    lStackX_20 = lVar7;
    psVar6 = param_2;
  }
  puStackX_18 = &UNK_1807ca030;
  __0exception_std__QEAA_AEBQEBD_Z(apuStack_80,&puStackX_18);
  apuStack_80[0] = &UNK_1807c9090;
  __0exception_std__QEAA_AEBV01__Z(apuStack_68,apuStack_80);
  apuStack_68[0] = &UNK_1807c9090;
  func_0x0001807464e2(apuStack_68,&UNK_18084e0d0);
  __1exception_std__UEAA_XZ(apuStack_80);
  return;
}

