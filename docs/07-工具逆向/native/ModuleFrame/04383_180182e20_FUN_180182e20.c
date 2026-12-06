
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int * FUN_180182e20(longlong param_1,int *param_2,longlong *param_3,longlong *param_4)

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
  longlong local_res8;
  undefined8 local_res10;
  longlong *local_res18;
  undefined1 local_28 [16];
  
  lVar1 = *param_3;
  local_res8 = param_1;
  local_res18 = param_3;
  if (lVar1 != 0) {
    FUN_1801940b0(lVar1);
  }
  FUN_1800d0140(param_1 + 0x58);
  local_res10 = *(undefined8 *)(param_1 + 0x58);
  uVar2 = *(undefined8 *)(param_1 + 0x68);
  *(undefined8 *)(param_1 + 0x70) = uVar2;
  FUN_1800d0b40((undefined8 *)(param_1 + 0x68),local_28,uVar2,0x10,&local_res10);
  lVar3 = local_res8;
  *(undefined8 *)(param_1 + 0x80) = 7;
  *(undefined8 *)(param_1 + 0x88) = 8;
  FUN_1800d0140(local_res8 + 0x18);
  local_res10 = *(undefined8 *)(lVar3 + 0x18);
  uVar2 = *(undefined8 *)(lVar3 + 0x28);
  *(undefined8 *)(lVar3 + 0x30) = uVar2;
  FUN_1800d0b40((undefined8 *)(lVar3 + 0x28),local_28,uVar2,0x10,&local_res10);
  *(undefined8 *)(lVar3 + 0x40) = 7;
  *(undefined8 *)(lVar3 + 0x48) = 8;
  FUN_180183d30(lVar3,param_2,param_4);
  plVar4 = local_res18;
  if (*param_2 == 0) {
    lVar3 = local_res18[3];
    if (lVar3 != 0) {
      piVar6 = (int *)FUN_180182e20(*(undefined8 *)(lVar3 + 0x20),local_28,lVar3,param_4);
      iVar7 = piVar6[1];
      iVar8 = piVar6[2];
      iVar9 = piVar6[3];
      *param_2 = *piVar6;
      param_2[1] = iVar7;
      param_2[2] = iVar8;
      param_2[3] = iVar9;
    }
    if ((*param_2 == 0) &&
       (cVar5 = FUN_18018a4a0(plVar4,param_4), lVar3 = local_res8, cVar5 != '\0')) {
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (longlong *)*param_4;
      }
      local_res18 = param_4;
      FUN_180191ed0(local_res8 + 0x138,&local_res8,&local_res18);
      iVar7 = _DAT_1802b1588;
      iVar8 = iRam00000001802b158c;
      iVar9 = iRam00000001802b1590;
      iVar10 = iRam00000001802b1594;
      if ((local_res8 != *(longlong *)(lVar3 + 0x138)) && ((int *)(local_res8 + 0x18) != (int *)0x0)
         ) {
        iVar7 = *(int *)(local_res8 + 0x18);
        iVar8 = *(int *)(local_res8 + 0x1c);
        iVar9 = *(int *)(local_res8 + 0x20);
        iVar10 = *(int *)(local_res8 + 0x24);
      }
      *param_2 = iVar7;
      param_2[1] = iVar8;
      param_2[2] = iVar9;
      param_2[3] = iVar10;
    }
  }
  if (lVar1 != 0) {
    FUN_1801941b0(lVar1);
  }
  return param_2;
}

