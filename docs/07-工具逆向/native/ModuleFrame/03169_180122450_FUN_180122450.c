
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180122450(undefined8 param_1,int *param_2,char *param_3,undefined4 param_4,longlong param_5,
                 char *param_6,char *param_7)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  int iVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined4 uVar8;
  int iVar9;
  undefined8 uVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_118 [32];
  longlong local_f8;
  char *local_f0;
  char *local_e8;
  undefined4 local_d8 [2];
  undefined *local_d0;
  undefined8 local_c8;
  char *local_c0;
  int *local_b8;
  longlong *local_b0;
  undefined8 local_a8;
  undefined1 local_a0;
  undefined7 uStack_9f;
  undefined8 local_90;
  ulonglong local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  undefined8 local_70;
  ulonglong local_68;
  void *local_60 [3];
  ulonglong local_48;
  ulonglong local_40;
  
  local_a8 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  local_d0 = (undefined *)CONCAT44(local_d0._4_4_,param_4);
  local_c0 = param_7;
  if ((((param_2 == (int *)0x0) || (param_3 == (char *)0x0)) || (param_5 == 0)) ||
     (param_6 == (char *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar10 = FUN_18001db50();
      local_f8 = CONCAT44(local_f8._4_4_,0x585);
      FUN_180015b40(uVar10,4,"[%s@%d] Param value is null","CUserModuleDelegate::GetBytes");
    }
    iVar7 = -0x1fffffff;
  }
  else {
    iVar7 = *param_2;
    local_c8 = *(undefined8 *)(param_2 + 2);
    if (iVar7 == -1) {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        uVar10 = FUN_18001db50();
        local_f8 = CONCAT44(local_f8._4_4_,0x58e);
        local_f0 = param_3;
        FUN_180015b40(uVar10,4,
                      "[%s@%d] Invalid input handle, can not find any module from it, szName=%s",
                      "CUserModuleDelegate::GetBytes");
      }
      iVar7 = -0x1ffffffa;
    }
    else {
      local_88 = 0xf;
      lVar11 = 0;
      local_90 = 0;
      local_a0 = 0;
      uVar8 = 0;
      lVar12 = lVar11;
      if (*param_3 != '\0') {
        lVar12 = -1;
        do {
          lVar12 = lVar12 + 1;
        } while (param_3[lVar12] != '\0');
      }
      FUN_180006300(&local_a0,param_3,lVar12);
      cVar6 = FUN_18012d130();
      if (cVar6 == '\0') {
        uVar10 = FUN_18008eac0();
        FUN_1800fb3d0(uVar10,&local_b8,iVar7,&local_a0);
        if (local_b8 == (int *)0x0) {
          cVar6 = FUN_18001dbc0(0);
          if (cVar6 != '\0') {
            local_f0 = (char *)FUN_18008f870(local_60,param_2);
            if (0xf < *(ulonglong *)(local_f0 + 0x18)) {
              local_f0 = *(char **)local_f0;
            }
            uVar10 = FUN_18001db50();
            local_f8 = CONCAT44(local_f8._4_4_,0x59b);
            local_e8 = param_3;
            FUN_180015b40(uVar10,0,"[%s@%d] Can not find any subscribe record, hInput=%s, szName=%s"
                          ,"CUserModuleDelegate::GetBytes");
            if (0xf < local_48) {
              operator_delete(local_60[0]);
            }
          }
          iVar7 = -0x1ffffce5;
        }
        else {
          local_d8[0] = 0;
          if (*local_b8 == 3) {
            iVar3 = local_b8[0x23];
            piVar2 = local_b8 + 0x24;
            local_68 = 0xf;
            local_70 = 0;
            local_80 = 0;
            if ((char)*piVar2 != '\0') {
              lVar11 = -1;
              do {
                lVar11 = lVar11 + 1;
              } while (*(char *)((longlong)piVar2 + lVar11) != '\0');
            }
            FUN_180006300(&local_80,piVar2,lVar11);
            uVar10 = local_c8;
            uVar8 = FUN_180125150();
            iVar4 = local_b8[1];
            cVar6 = FUN_1800bd0b0();
            if (cVar6 == '\0') {
              uVar10 = FUN_18008e7e0(uVar10);
              local_e8 = (char *)local_d8;
              local_f0 = param_6;
              local_f8 = param_5;
              iVar7 = FUN_1800cb060(uVar10,iVar3,&local_80,uVar8);
            }
            else {
              local_d0 = &DAT_1802b2208;
              FUN_1801e56b0(&DAT_1802b2208);
              uVar10 = FUN_18008ea30();
              local_e8 = (char *)local_d8;
              local_f0 = param_6;
              local_f8 = param_5;
              iVar9 = FUN_1800cb060(uVar10,iVar3,&local_80,uVar8);
              iVar7 = 0;
              if (iVar9 != 0) {
                uVar10 = FUN_18008e7e0(local_c8);
                local_e8 = (char *)local_d8;
                local_f0 = param_6;
                local_f8 = param_5;
                iVar7 = FUN_1800cb060(uVar10,iVar3,&local_80,uVar8);
              }
              FUN_1801e5770(&DAT_1802b2208);
            }
            if ((iVar7 == 0) && (iVar4 != 1)) {
              local_d8[0] = 1;
            }
            uVar8 = local_d8[0];
            if (0xf < local_68) {
              operator_delete((void *)CONCAT71(uStack_7f,local_80));
            }
          }
          else {
            cVar6 = FUN_18001dbc0(4);
            if (cVar6 != '\0') {
              uVar10 = FUN_18001db50();
              local_f8 = CONCAT44(local_f8._4_4_,0x5c6);
              local_f0 = param_3;
              FUN_180015b40(uVar10,4,
                            "[%s@%d] Subscribe parameter error, can not find any match, szName=%s",
                            "CUserModuleDelegate::GetBytes");
            }
            local_d8[0] = 0;
            iVar7 = -0x1ffffce4;
          }
          if (local_c0 != (char *)0x0) {
            *(undefined4 *)local_c0 = uVar8;
          }
        }
        plVar5 = local_b0;
        if (local_b0 != (longlong *)0x0) {
          LOCK();
          plVar1 = local_b0 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*local_b0)(local_b0);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_b0 + 8))();
            }
          }
        }
      }
      else {
        uVar10 = FUN_18008ea80();
        local_e8 = local_c0;
        local_f0 = param_6;
        local_f8 = param_5;
        iVar7 = FUN_1800cb060(uVar10,iVar7,&local_a0,(ulonglong)local_d0 & 0xffffffff);
      }
      if (0xf < local_88) {
        operator_delete((void *)CONCAT71(uStack_9f,local_a0));
      }
    }
  }
  return iVar7;
}

