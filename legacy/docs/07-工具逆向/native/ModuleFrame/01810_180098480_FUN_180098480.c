
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180098480(undefined8 param_1,undefined4 param_2,undefined8 *param_3,int param_4,char *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  undefined1 auStack_f8 [32];
  undefined4 local_d8;
  undefined4 local_d0;
  undefined8 *local_c8;
  int local_c0;
  longlong local_b8;
  longlong *local_b0;
  longlong local_a8;
  longlong *local_a0;
  undefined1 local_98 [16];
  undefined8 local_88;
  undefined8 local_80;
  undefined *local_78;
  undefined8 local_70;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_f8;
  if (param_5 == (char *)0x0) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18001db50();
      local_d8 = 0x452;
      FUN_180015b40(uVar7,4,"[%s@%d] Param value is null",
                    "CGlobalVarBindingHandler::SetGlobalVarString");
    }
    uVar6 = 0xe0000001;
  }
  else {
    if (((param_4 == 0) && (iVar5 = FUN_18009a900(), iVar5 != 0)) &&
       (cVar4 = FUN_18001dbc0(4), cVar4 != '\0')) {
      puVar8 = param_3;
      if (0xf < (ulonglong)param_3[3]) {
        puVar8 = (undefined8 *)*param_3;
      }
      uVar7 = FUN_18001db50();
      local_d8 = 0x45c;
      local_d0 = param_2;
      local_c8 = puVar8;
      local_c0 = iVar5;
      FUN_180015b40(uVar7,4,"[%s@%d] ##[Global %d]## string field name[%s] clear fail, return %x",
                    "CGlobalVarBindingHandler::SetGlobalVarString");
    }
    local_78 = &DAT_1802b2208;
    FUN_1801e5810(&DAT_1802b2208);
    local_50 = 0xf;
    lVar9 = 0;
    local_58 = 0;
    local_68 = 0;
    if (*param_5 != '\0') {
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (param_5[lVar9] != '\0');
    }
    FUN_180006300(&local_68,param_5,lVar9);
    if ((DAT_1802b3b48 & 1) == 0) {
      DAT_1802b3b48 = DAT_1802b3b48 | 1;
      FUN_1800c92a0(&DAT_1802b3b50);
      atexit((_func_5014 *)&LAB_180202f20);
    }
    FUN_1800cb190(&DAT_1802b3b50,&local_b8,param_2);
    plVar3 = local_b0;
    if (local_b8 == 0) {
      if (local_b0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_b0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_b0)(local_b0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_b0 + 8))();
          }
        }
      }
      uVar6 = 0xe0000003;
    }
    else {
      FUN_1800f75f0(local_b8,&local_a8,param_3);
      if (local_a8 == 0) {
        if (local_a0 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_a0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_a0)(local_a0);
            LOCK();
            piVar2 = (int *)((longlong)local_a0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_a0 + 8))(local_a0);
            }
          }
        }
        uVar6 = 0xe0000003;
      }
      else {
        local_80 = 0xf;
        local_88 = 0;
        local_98[0] = 0;
        FUN_180006470(local_98,&local_68,0,0xffffffffffffffff);
        uVar6 = FUN_18000ffe0(local_a8,param_4,local_98);
        if (local_a0 != (longlong *)0x0) {
          LOCK();
          plVar3 = local_a0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*local_a0)(local_a0);
            LOCK();
            piVar2 = (int *)((longlong)local_a0 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*local_a0 + 8))(local_a0);
            }
          }
        }
      }
      plVar3 = local_b0;
      if (local_b0 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_b0 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_b0)(local_b0);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_b0 + 8))();
          }
        }
      }
    }
    if (0xf < local_50) {
      operator_delete((void *)CONCAT71(uStack_67,local_68));
    }
    FUN_1801e5770(&DAT_1802b2208);
  }
  return uVar6;
}

