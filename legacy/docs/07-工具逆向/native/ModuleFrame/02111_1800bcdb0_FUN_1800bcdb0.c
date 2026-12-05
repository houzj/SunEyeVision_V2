
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_1800bcdb0(undefined8 param_1,int *param_2)

{
  int *piVar1;
  int iVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined8 uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  ulonglong uVar9;
  undefined1 auStack_e8 [32];
  uint *local_c8;
  undefined1 *local_c0;
  int *local_b8;
  uint local_a8;
  undefined1 local_a4 [4];
  undefined *local_a0;
  undefined8 local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined1 local_70;
  undefined7 uStack_6f;
  undefined8 local_60;
  ulonglong local_58;
  undefined1 local_50;
  undefined7 uStack_4f;
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_98 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  uVar7 = 0;
  local_a8 = 0;
  iVar2 = *param_2;
  if ((iVar2 != 0) && (iVar2 != 1)) {
    if (iVar2 == 2) {
      uVar7 = (ulonglong)(uint)param_2[1];
    }
    else if (iVar2 == 3) {
      iVar2 = param_2[1];
      cVar3 = FUN_1800bd0b0(0,iVar2);
      if (cVar3 == '\0') {
        piVar1 = param_2 + 2;
        local_38 = 0xf;
        local_40 = 0;
        local_50 = 0;
        uVar8 = uVar7;
        if ((char)*piVar1 != '\0') {
          uVar8 = 0xffffffffffffffff;
          do {
            uVar8 = uVar8 + 1;
          } while (*(char *)((longlong)piVar1 + uVar8) != '\0');
        }
        FUN_180006300(&local_50,piVar1,uVar8);
        uVar6 = FUN_18008e7e0(0);
        local_c0 = local_a4;
        local_c8 = &local_a8;
        iVar5 = FUN_1800ca890(uVar6,iVar2,&local_50,0);
        if (0xf < local_38) {
          operator_delete((void *)CONCAT71(uStack_4f,local_50));
        }
        local_38 = 0xf;
        local_40 = 0;
        local_50 = 0;
      }
      else {
        local_a0 = &DAT_1802b2208;
        FUN_1801e56b0(&DAT_1802b2208);
        piVar1 = param_2 + 2;
        local_78 = 0xf;
        local_80 = 0;
        local_90 = 0;
        uVar8 = 0xffffffffffffffff;
        uVar9 = uVar7;
        if ((char)*piVar1 != '\0') {
          uVar9 = 0xffffffffffffffff;
          do {
            uVar9 = uVar9 + 1;
          } while (*(char *)((longlong)piVar1 + uVar9) != '\0');
        }
        FUN_180006300(&local_90,piVar1,uVar9);
        uVar6 = FUN_18008ea30();
        local_c0 = local_a4;
        local_c8 = &local_a8;
        iVar4 = FUN_1800ca890(uVar6,iVar2,&local_90,0);
        if (0xf < local_78) {
          operator_delete((void *)CONCAT71(uStack_8f,local_90));
        }
        local_78 = 0xf;
        local_80 = 0;
        local_90 = 0;
        iVar5 = 0;
        if (iVar4 != 0) {
          local_58 = 0xf;
          local_60 = 0;
          local_70 = 0;
          cVar3 = (char)*piVar1;
          uVar9 = uVar7;
          while (cVar3 != '\0') {
            uVar8 = uVar8 + 1;
            uVar9 = uVar8;
            cVar3 = *(char *)((longlong)piVar1 + uVar8);
          }
          FUN_180006300(&local_70,piVar1,uVar9);
          uVar6 = FUN_18008e7e0(0);
          local_c0 = local_a4;
          local_c8 = &local_a8;
          iVar5 = FUN_1800ca890(uVar6,iVar2,&local_70,0);
          if (0xf < local_58) {
            operator_delete((void *)CONCAT71(uStack_6f,local_70));
          }
          local_58 = 0xf;
          local_60 = 0;
          local_70 = 0;
        }
        FUN_1801e5770(&DAT_1802b2208);
      }
      if (iVar5 == 0) {
        uVar7 = (ulonglong)local_a8;
      }
      else {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18001db50();
          local_c0 = (undefined1 *)CONCAT44(local_c0._4_4_,param_2[1]);
          local_c8 = (uint *)CONCAT44(local_c8._4_4_,0x2fe);
          local_b8 = param_2 + 2;
          FUN_180015b40(uVar6,4,"[%s@%d] Get index from variable[%d, %s] faild, use 0 instead",
                        "CModuleParamBindingHandler::GetIndexFromVariable");
        }
      }
    }
    else {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18001db50();
        local_c8 = (uint *)CONCAT44(local_c8._4_4_,0x306);
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid index param, please have a check",
                      "CModuleParamBindingHandler::GetIndexFromVariable");
      }
    }
  }
  return uVar7;
}

