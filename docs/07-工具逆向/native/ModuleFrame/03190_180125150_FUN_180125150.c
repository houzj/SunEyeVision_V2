
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_180125150(undefined8 param_1,int *param_2,ulonglong param_3,undefined8 param_4)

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
  undefined1 auStack_f8 [32];
  uint *local_d8;
  undefined1 *local_d0;
  int *local_c8;
  uint local_b8;
  undefined1 local_b4 [4];
  undefined *local_b0;
  undefined8 local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  ulonglong local_40;
  
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  uVar7 = 0;
  local_b8 = 0;
  iVar2 = *param_2;
  if (iVar2 != 0) {
    if (iVar2 == 1) {
      uVar7 = param_3 & 0xffffffff;
    }
    else if (iVar2 == 2) {
      uVar7 = (ulonglong)(uint)param_2[1];
    }
    else if (iVar2 == 3) {
      iVar2 = param_2[1];
      cVar3 = FUN_1800bd0b0(0,iVar2);
      if (cVar3 == '\0') {
        piVar1 = param_2 + 2;
        local_48 = 0xf;
        local_50 = 0;
        local_60 = 0;
        uVar8 = uVar7;
        if ((char)*piVar1 != '\0') {
          uVar8 = 0xffffffffffffffff;
          do {
            uVar8 = uVar8 + 1;
          } while (*(char *)((longlong)piVar1 + uVar8) != '\0');
        }
        FUN_180006300(&local_60,piVar1,uVar8);
        uVar6 = FUN_18008e7e0(param_4);
        local_d0 = local_b4;
        local_d8 = &local_b8;
        iVar5 = FUN_1800ca890(uVar6,iVar2,&local_60,0);
        if (0xf < local_48) {
          operator_delete((void *)CONCAT71(uStack_5f,local_60));
        }
        local_48 = 0xf;
        local_50 = 0;
        local_60 = 0;
      }
      else {
        local_b0 = &DAT_1802b2208;
        FUN_1801e56b0(&DAT_1802b2208);
        piVar1 = param_2 + 2;
        local_88 = 0xf;
        local_90 = 0;
        local_a0 = 0;
        uVar8 = 0xffffffffffffffff;
        uVar9 = uVar7;
        if ((char)*piVar1 != '\0') {
          uVar9 = 0xffffffffffffffff;
          do {
            uVar9 = uVar9 + 1;
          } while (*(char *)((longlong)piVar1 + uVar9) != '\0');
        }
        FUN_180006300(&local_a0,piVar1,uVar9);
        uVar6 = FUN_18008ea30();
        local_d0 = local_b4;
        local_d8 = &local_b8;
        iVar4 = FUN_1800ca890(uVar6,iVar2,&local_a0,0);
        if (0xf < local_88) {
          operator_delete((void *)CONCAT71(uStack_9f,local_a0));
        }
        local_88 = 0xf;
        local_90 = 0;
        local_a0 = 0;
        iVar5 = 0;
        if (iVar4 != 0) {
          local_68 = 0xf;
          local_70 = 0;
          local_80 = 0;
          cVar3 = (char)*piVar1;
          uVar9 = uVar7;
          while (cVar3 != '\0') {
            uVar8 = uVar8 + 1;
            uVar9 = uVar8;
            cVar3 = *(char *)((longlong)piVar1 + uVar8);
          }
          FUN_180006300(&local_80,piVar1,uVar9);
          uVar6 = FUN_18008e7e0(param_4);
          local_d0 = local_b4;
          local_d8 = &local_b8;
          iVar5 = FUN_1800ca890(uVar6,iVar2,&local_80,0);
          if (0xf < local_68) {
            operator_delete((void *)CONCAT71(uStack_7f,local_80));
          }
          local_68 = 0xf;
          local_70 = 0;
          local_80 = 0;
        }
        FUN_1801e5770(&DAT_1802b2208);
      }
      if (iVar5 == 0) {
        uVar7 = (ulonglong)local_b8;
      }
      else {
        cVar3 = FUN_18001dbc0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18001db50();
          local_d0 = (undefined1 *)CONCAT44(local_d0._4_4_,param_2[1]);
          local_d8 = (uint *)CONCAT44(local_d8._4_4_,0x87d);
          local_c8 = param_2 + 2;
          FUN_180015b40(uVar6,4,"[%s@%d] Get index from variable[%d, %s] faild, use 0 instead",
                        "CUserModuleDelegate::GetIndexFromVariable");
        }
      }
    }
    else {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18001db50();
        local_d8 = (uint *)CONCAT44(local_d8._4_4_,0x885);
        FUN_180015b40(uVar6,4,"[%s@%d] Invalid index param, please have a check",
                      "CUserModuleDelegate::GetIndexFromVariable");
      }
    }
  }
  return uVar7;
}

