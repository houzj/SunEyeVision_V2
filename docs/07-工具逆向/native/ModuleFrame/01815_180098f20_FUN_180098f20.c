
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4
FUN_180098f20(longlong param_1,ulonglong param_2,longlong *param_3,undefined4 param_4,
             longlong param_5,undefined4 param_6,undefined8 param_7,char param_8)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  longlong lVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong *plVar10;
  longlong lVar11;
  undefined1 auStack_138 [32];
  longlong local_118;
  undefined8 local_110;
  longlong *local_108;
  undefined4 local_100;
  uint local_f8 [2];
  longlong local_f0;
  longlong *local_e8;
  longlong local_e0 [2];
  undefined *local_d0;
  char local_c8 [128];
  ulonglong local_48;
  
  local_e0[1] = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  local_f8[0] = (uint)param_2;
  local_e0[0] = 0;
  plVar10 = param_3;
  if (0xf < (ulonglong)param_3[3]) {
    plVar10 = (longlong *)*param_3;
  }
  if ((DAT_1802b4358 & 1) == 0) {
    DAT_1802b4358 = DAT_1802b4358 | 1;
    FUN_18008f1a0();
    atexit(thunk_FUN_18008f260);
    param_2 = (ulonglong)local_f8[0];
  }
  if ((int)param_2 != -1) {
    local_108 = local_e0;
    local_110 = CONCAT44(local_110._4_4_,param_6);
    local_118 = param_5;
    iVar5 = FUN_1800eea40(&DAT_1802b4360,param_2,plVar10,param_4);
    lVar9 = local_e0[0];
    if (iVar5 == 0) goto LAB_180099036;
  }
  cVar4 = FUN_18001dbc0(4);
  lVar9 = param_5;
  if (cVar4 != '\0') {
    plVar10 = param_3;
    if (0xf < (ulonglong)param_3[3]) {
      plVar10 = (longlong *)*param_3;
    }
    uVar8 = FUN_18001db50();
    local_100 = param_6;
    local_110 = CONCAT44(local_110._4_4_,local_f8[0]);
    local_118 = CONCAT44(local_118._4_4_,0x4c9);
    local_108 = plVar10;
    FUN_180015b40(uVar8,4,
                  "[%s@%d] GetSafePointerResultCache fail, module[%d], param name[%s], data len[%d]"
                  ,"CGlobalVarBindingHandler::SetGlobalVarPointset");
  }
LAB_180099036:
  if (param_8 != '\0') {
    lVar7 = FUN_18009aab0(param_1 + 0x18,local_f8);
    lVar7 = FUN_180007510(*(undefined8 *)(lVar7 + 0x18));
    FUN_18003fca0(lVar7,"pointset");
    *(uint *)(lVar7 + 0x10) = *(uint *)(lVar7 + 0x10) | 1;
    plVar10 = *(longlong **)(lVar7 + 0x18);
    if (plVar10 == DAT_1802b15e8) {
      FUN_180001ac0(lVar7 + 0x18,param_3);
    }
    else if (plVar10 != param_3) {
      FUN_180006470(plVar10,param_3,0,0xffffffffffffffff);
    }
    local_118 = lVar9;
    FUN_18009af70(local_c8,0x80,"%d_%p",param_6);
    uVar8 = FUN_18000de60(lVar7 + 0x28);
    if (local_c8[0] == '\0') {
      lVar11 = 0;
    }
    else {
      lVar7 = -1;
      do {
        lVar11 = lVar7 + 1;
        lVar3 = lVar7 + 1;
        lVar7 = lVar11;
      } while (local_c8[lVar3] != '\0');
    }
    FUN_180006300(uVar8,local_c8,lVar11);
  }
  local_d0 = &DAT_1802b2208;
  FUN_1801e5810(&DAT_1802b2208);
  if ((DAT_1802b3b48 & 1) == 0) {
    DAT_1802b3b48 = DAT_1802b3b48 | 1;
    FUN_1800c92a0(&DAT_1802b3b50);
    atexit((_func_5014 *)&LAB_180202f20);
  }
  if (lVar9 == 0) {
    uVar6 = 0xe0000001;
  }
  else {
    FUN_1800cb190(&DAT_1802b3b50,&local_f0,local_f8[0]);
    plVar10 = local_e8;
    if (local_f0 == 0) {
      if (local_e8 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_e8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_e8)(local_e8);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_e8 + 8))();
          }
        }
      }
      uVar6 = 0xe0000003;
    }
    else {
      local_110 = 0;
      local_118 = CONCAT44(local_118._4_4_,param_6);
      uVar6 = FUN_1800f5210(local_f0,param_3,param_4,lVar9);
      plVar10 = local_e8;
      if (local_e8 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_e8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_e8)(local_e8);
          LOCK();
          piVar2 = (int *)((longlong)plVar10 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_e8 + 8))();
          }
        }
      }
    }
  }
  FUN_1801e5770(&DAT_1802b2208);
  return uVar6;
}

