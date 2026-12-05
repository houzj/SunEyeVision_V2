
longlong * FUN_1801ca8d0(longlong *param_1,longlong *param_2,uint *param_3)

{
  longlong lVar1;
  ldiv_t lVar2;
  undefined8 *puVar3;
  int iVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  undefined8 *local_res8;
  
  lVar2 = ldiv((*param_3 ^ 0xdeadbeef) & 0x7fffffff,0x1f31d);
  local_res8._0_4_ = lVar2.quot;
  iVar4 = lVar2.rem * 0x41a7 + (int)local_res8 * -0xb14;
  if (iVar4 < 0) {
    iVar4 = iVar4 + 0x7fffffff;
  }
  uVar5 = (longlong)iVar4 & param_1[5];
  if ((ulonglong)param_1[6] <= uVar5) {
    uVar5 = uVar5 + (-1 - ((ulonglong)param_1[5] >> 1));
  }
  lVar1 = param_1[2];
  local_res8 = (undefined8 *)*param_1;
  puVar3 = *(undefined8 **)(lVar1 + uVar5 * 0x10);
  while( true ) {
    puVar6 = local_res8;
    if (*(undefined8 **)(lVar1 + uVar5 * 0x10) != local_res8) {
      puVar6 = (undefined8 *)**(undefined8 **)(lVar1 + uVar5 * 0x10 + 8);
    }
    if (puVar3 == puVar6) break;
    if (puVar3[2] == *(longlong *)param_3) {
      if (*(longlong *)param_3 == puVar3[2]) {
        local_res8 = puVar3;
      }
      *param_2 = (longlong)local_res8;
      return param_2;
    }
    puVar3 = (undefined8 *)*puVar3;
  }
  *param_2 = (longlong)local_res8;
  return param_2;
}

