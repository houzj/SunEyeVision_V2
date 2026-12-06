
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int * FUN_180183db0(longlong *param_1,int *param_2,longlong *param_3,longlong *param_4)

{
  longlong lVar1;
  char cVar2;
  int *piVar3;
  longlong lVar4;
  int iVar5;
  int iVar6;
  int iVar7;
  int iVar8;
  longlong *local_res8;
  longlong local_res10;
  undefined8 uVar9;
  undefined1 local_30 [24];
  
  uVar9 = 0xfffffffffffffffe;
  local_res8 = param_1;
  if (param_3 == (longlong *)*param_1) {
    lVar4 = 0;
    local_res10 = 0;
  }
  else {
    lVar4 = *param_3;
    local_res10 = lVar4;
    if (lVar4 != 0) {
      FUN_1801940b0(lVar4);
    }
  }
  FUN_180183d30(param_3[4],param_2,param_4);
  if (*param_2 == 0) {
    if (param_3[3] != 0) {
      piVar3 = (int *)FUN_180183db0(local_res8,local_30,param_3[3],param_4,uVar9);
      iVar5 = piVar3[1];
      iVar6 = piVar3[2];
      iVar7 = piVar3[3];
      *param_2 = *piVar3;
      param_2[1] = iVar5;
      param_2[2] = iVar6;
      param_2[3] = iVar7;
    }
    if ((*param_2 == 0) && (cVar2 = FUN_18018a4a0(param_3,param_4), cVar2 != '\0')) {
      lVar1 = param_3[4];
      if (0xf < (ulonglong)param_4[3]) {
        param_4 = (longlong *)*param_4;
      }
      local_res8 = param_4;
      FUN_180191ed0((longlong *)(lVar1 + 0x138),&local_res10,&local_res8);
      iVar5 = _DAT_1802b1588;
      iVar6 = iRam00000001802b158c;
      iVar7 = iRam00000001802b1590;
      iVar8 = iRam00000001802b1594;
      if ((local_res10 != *(longlong *)(lVar1 + 0x138)) &&
         ((int *)(local_res10 + 0x18) != (int *)0x0)) {
        iVar5 = *(int *)(local_res10 + 0x18);
        iVar6 = *(int *)(local_res10 + 0x1c);
        iVar7 = *(int *)(local_res10 + 0x20);
        iVar8 = *(int *)(local_res10 + 0x24);
      }
      *param_2 = iVar5;
      param_2[1] = iVar6;
      param_2[2] = iVar7;
      param_2[3] = iVar8;
    }
  }
  if (lVar4 != 0) {
    FUN_1801941b0(lVar4);
  }
  return param_2;
}

