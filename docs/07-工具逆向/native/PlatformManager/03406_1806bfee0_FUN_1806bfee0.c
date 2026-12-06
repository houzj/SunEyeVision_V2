
longlong * FUN_1806bfee0(longlong *param_1,longlong *param_2,uint *param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  int iVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  undefined8 *puStackX_8;
  
  uVar2 = ldiv((*param_3 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
  puStackX_8._0_4_ = (int)uVar2;
  iVar4 = (int)((ulonglong)uVar2 >> 0x20) * 0x41a7 + (int)puStackX_8 * -0xb14;
  if (iVar4 < 0) {
    iVar4 = iVar4 + 0x7fffffff;
  }
  uVar5 = (longlong)iVar4 & param_1[5];
  if ((ulonglong)param_1[6] <= uVar5) {
    uVar5 = uVar5 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  lVar1 = param_1[2];
  puStackX_8 = (undefined8 *)*param_1;
  puVar3 = *(undefined8 **)(lVar1 + uVar5 * 0x10);
  while( true ) {
    puVar6 = puStackX_8;
    if (*(undefined8 **)(lVar1 + uVar5 * 0x10) != puStackX_8) {
      puVar6 = (undefined8 *)**(undefined8 **)(lVar1 + uVar5 * 0x10 + 8);
    }
    if (puVar3 == puVar6) break;
    if (puVar3[2] == *(longlong *)param_3) {
      if (*(longlong *)param_3 == puVar3[2]) {
        puStackX_8 = puVar3;
      }
      *param_2 = (longlong)puStackX_8;
      return param_2;
    }
    puVar3 = (undefined8 *)*puVar3;
  }
  *param_2 = (longlong)puStackX_8;
  return param_2;
}

