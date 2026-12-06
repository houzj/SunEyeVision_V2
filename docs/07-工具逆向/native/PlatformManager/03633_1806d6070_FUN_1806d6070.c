
int * FUN_1806d6070(longlong *param_1,int *param_2,longlong *param_3,longlong *param_4)

{
  longlong lVar1;
  char cVar2;
  int *piVar3;
  longlong lVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  longlong *plStackX_8;
  longlong lStackX_10;
  undefined8 uVar9;
  undefined1 auStack_30 [24];
  
  uVar9 = 0xfffffffffffffffe;
  plStackX_8 = param_1;
  if (param_3 == (longlong *)*param_1) {
    lVar4 = 0;
    lStackX_10 = 0;
  }
  else {
    lVar4 = *param_3;
    lStackX_10 = lVar4;
    if (lVar4 != 0) {
      func_0x0001806e5a40(lVar4);
    }
  }
  FUN_1806d5ff0(param_3[4],param_2,param_4);
  if (*param_2 == 0) {
    if (param_3[3] != 0) {
      piVar3 = (int *)FUN_1806d6070(plStackX_8,auStack_30,param_3[3],param_4,uVar9);
      iVar5 = piVar3[1];
      iVar6 = piVar3[2];
      iVar7 = piVar3[3];
      *param_2 = *piVar3;
      param_2[1] = iVar5;
      param_2[2] = iVar6;
      param_2[3] = iVar7;
    }
    if ((*param_2 == 0) && (cVar2 = FUN_1806dc760(param_3,param_4), cVar2 != '\0')) {
      lVar1 = param_3[4];
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (longlong *)*param_4;
      }
      plStackX_8 = param_4;
      FUN_1806e3900((longlong *)(lVar1 + 0x138),&lStackX_10,&plStackX_8);
      iVar5 = iRam000000018085cdd0;
      iVar6 = iRam000000018085cdd4;
      iVar7 = iRam000000018085cdd8;
      iVar8 = iRam000000018085cddc;
      if ((lStackX_10 != *(longlong *)(lVar1 + 0x138)) && ((int *)(lStackX_10 + 0x18) != (int *)0x0)
         ) {
        iVar5 = *(int *)(lStackX_10 + 0x18);
        iVar6 = *(int *)(lStackX_10 + 0x1c);
        iVar7 = *(int *)(lStackX_10 + 0x20);
        iVar8 = *(int *)(lStackX_10 + 0x24);
      }
      *param_2 = iVar5;
      param_2[1] = iVar6;
      param_2[2] = iVar7;
      param_2[3] = iVar8;
    }
  }
  if (lVar4 != 0) {
    func_0x0001806e5b40(lVar4);
  }
  return param_2;
}

