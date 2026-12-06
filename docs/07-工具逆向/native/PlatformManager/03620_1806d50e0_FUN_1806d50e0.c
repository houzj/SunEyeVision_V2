
int * FUN_1806d50e0(longlong param_1,int *param_2,longlong *param_3,longlong *param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int *piVar6;
  int iVar7;
  int iVar8;
  int iVar9;
  int iVar10;
  longlong lStackX_8;
  undefined8 uStackX_10;
  longlong *plStackX_18;
  undefined1 auStack_28 [16];
  
  lVar1 = *param_3;
  lStackX_8 = param_1;
  plStackX_18 = param_3;
  if (lVar1 != 0) {
    func_0x0001806e5a40(lVar1);
  }
  FUN_18059fa80(param_1 + 0x58);
  uStackX_10 = *(undefined8 *)(param_1 + 0x58);
  uVar2 = *(undefined8 *)(param_1 + 0x68);
  *(undefined8 *)(param_1 + 0x70) = uVar2;
  FUN_1806dfb20((undefined8 *)(param_1 + 0x68),auStack_28,uVar2,0x10,&uStackX_10);
  lVar3 = lStackX_8;
  *(undefined8 *)(param_1 + 0x80) = 7;
  *(undefined8 *)(param_1 + 0x88) = 8;
  FUN_18059fa80(lStackX_8 + 0x18);
  uStackX_10 = *(undefined8 *)(lVar3 + 0x18);
  uVar2 = *(undefined8 *)(lVar3 + 0x28);
  *(undefined8 *)(lVar3 + 0x30) = uVar2;
  FUN_1806dfb20((undefined8 *)(lVar3 + 0x28),auStack_28,uVar2,0x10,&uStackX_10);
  *(undefined8 *)(lVar3 + 0x40) = 7;
  *(undefined8 *)(lVar3 + 0x48) = 8;
  FUN_1806d5ff0(lVar3,param_2,param_4);
  plVar4 = plStackX_18;
  if (*param_2 == 0) {
    lVar3 = plStackX_18[3];
    if (lVar3 != 0) {
      piVar6 = (int *)FUN_1806d50e0(*(undefined8 *)(lVar3 + 0x20),auStack_28,lVar3,param_4);
      iVar7 = piVar6[1];
      iVar8 = piVar6[2];
      iVar9 = piVar6[3];
      *param_2 = *piVar6;
      param_2[1] = iVar7;
      param_2[2] = iVar8;
      param_2[3] = iVar9;
    }
    if ((*param_2 == 0) && (cVar5 = FUN_1806dc760(plVar4,param_4), lVar3 = lStackX_8, cVar5 != '\0')
       ) {
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (longlong *)*param_4;
      }
      plStackX_18 = param_4;
      FUN_1806e3900(lStackX_8 + 0x138,&lStackX_8,&plStackX_18);
      iVar7 = iRam000000018085cdd0;
      iVar8 = iRam000000018085cdd4;
      iVar9 = iRam000000018085cdd8;
      iVar10 = iRam000000018085cddc;
      if ((lStackX_8 != *(longlong *)(lVar3 + 0x138)) && ((int *)(lStackX_8 + 0x18) != (int *)0x0))
      {
        iVar7 = *(int *)(lStackX_8 + 0x18);
        iVar8 = *(int *)(lStackX_8 + 0x1c);
        iVar9 = *(int *)(lStackX_8 + 0x20);
        iVar10 = *(int *)(lStackX_8 + 0x24);
      }
      *param_2 = iVar7;
      param_2[1] = iVar8;
      param_2[2] = iVar9;
      param_2[3] = iVar10;
    }
  }
  if (lVar1 != 0) {
    func_0x0001806e5b40(lVar1);
  }
  return param_2;
}

