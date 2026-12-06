
void FUN_1805847c0(longlong *param_1,longlong param_2,char *param_3,undefined8 param_4)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  char *pcVar6;
  longlong lVar7;
  undefined *puStackX_18;
  longlong lStackX_20;
  undefined8 uVar8;
  undefined *apuStack_80 [3];
  undefined *apuStack_68 [5];
  
  uVar8 = 0xfffffffffffffffe;
  lVar4 = memchr(param_2,0x7d,(longlong)param_3 - param_2,param_4,0xfffffffffffffffe);
  while( true ) {
    if (lVar4 == 0) {
      lVar4 = *param_1;
      lVar7 = (longlong)param_3 - param_2;
      puVar3 = *(undefined8 **)(lVar4 + 0x18);
      lVar2 = puVar3[2];
      uVar1 = lVar2 + lVar7;
      if ((ulonglong)puVar3[3] < uVar1) {
        (**(code **)*puVar3)(puVar3,uVar1);
      }
      puVar3[2] = uVar1;
      if (lVar7 != 0) {
        memmove(puVar3[1] + lVar2,param_2,lVar7);
      }
      *(undefined8 **)(lVar4 + 0x18) = puVar3;
      return;
    }
    pcVar6 = (char *)(lVar4 + 1);
    if ((pcVar6 == param_3) || (*pcVar6 != '}')) break;
    lVar2 = *param_1;
    lVar5 = (longlong)pcVar6 - param_2;
    puVar3 = *(undefined8 **)(lVar2 + 0x18);
    lVar7 = puVar3[2];
    uVar1 = lVar7 + lVar5;
    if ((ulonglong)puVar3[3] < uVar1) {
      (**(code **)*puVar3)(puVar3,uVar1);
    }
    puVar3[2] = uVar1;
    lVar7 = puVar3[1] + lVar7;
    if (lVar5 != 0) {
      memmove(lVar7,param_2,lVar5);
      lVar7 = lVar7 + lVar5;
    }
    *(undefined8 **)(lVar2 + 0x18) = puVar3;
    param_2 = lVar4 + 2;
    lStackX_20 = lVar7;
    lVar4 = memchr(param_2,0x7d,(longlong)param_3 - param_2,param_4,uVar8);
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

