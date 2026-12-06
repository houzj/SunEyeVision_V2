
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_1800d5de0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 uVar8;
  undefined4 local_res8 [2];
  undefined4 local_res10 [2];
  undefined4 local_78;
  undefined4 uStack_74;
  undefined4 uStack_70;
  undefined4 uStack_6c;
  undefined4 local_68;
  undefined4 uStack_64;
  undefined4 uStack_60;
  undefined4 uStack_5c;
  undefined4 local_58;
  undefined4 uStack_54;
  undefined4 uStack_50;
  undefined4 uStack_4c;
  undefined4 local_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined4 uStack_3c;
  undefined4 local_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  
  local_78 = *(undefined4 *)(param_1 + 0x40);
  uStack_74 = *(undefined4 *)(param_1 + 0x44);
  uStack_70 = *(undefined4 *)(param_1 + 0x48);
  uStack_6c = *(undefined4 *)(param_1 + 0x4c);
  local_res10[0] = 0;
  local_res8[0] = 0;
  iVar6 = FUN_1801e42d0(&local_78,local_res10,local_res8);
  if (iVar6 == 0) {
    local_res8[0] = FUN_1801e84b0(local_res10[0]);
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = (longlong *)0x0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    plVar4 = DAT_1802b2240;
    lVar3 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar3 == 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar3 + 0x40);
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar4 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (iVar6 < 3) {
        local_58 = *(undefined4 *)(param_1 + 0x40);
        uStack_54 = *(undefined4 *)(param_1 + 0x44);
        uStack_50 = *(undefined4 *)(param_1 + 0x48);
        uStack_4c = *(undefined4 *)(param_1 + 0x4c);
        uVar7 = FUN_1801e4340(&local_58);
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        FUN_180015b40(&DAT_1802b2230,2,
                      "[%s@%d] Set thread[tid=%llu] sched param: policy=%d, priority=%d",
                      "CModuleRstDispatcher::PromotePriority",0x215,uVar7,local_res10[0],
                      local_res8[0]);
      }
    }
    local_48 = *(undefined4 *)(param_1 + 0x40);
    uStack_44 = *(undefined4 *)(param_1 + 0x44);
    uStack_40 = *(undefined4 *)(param_1 + 0x48);
    uStack_3c = *(undefined4 *)(param_1 + 0x4c);
    iVar6 = FUN_1801e5c50(&local_48,local_res10[0],local_res8);
    if (iVar6 == 0) {
      return 1;
    }
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      local_38 = *(undefined4 *)(param_1 + 0x40);
      uStack_34 = *(undefined4 *)(param_1 + 0x44);
      uStack_30 = *(undefined4 *)(param_1 + 0x48);
      uStack_2c = *(undefined4 *)(param_1 + 0x4c);
      uVar7 = FUN_1801e4340(&local_38);
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Set thread[tid=%llu] sched param failed, return code: %d",
                    "CModuleRstDispatcher::PromotePriority",0x21a,uVar7,iVar6);
      return 0;
    }
  }
  else {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      local_68 = *(undefined4 *)(param_1 + 0x40);
      uStack_64 = *(undefined4 *)(param_1 + 0x44);
      uStack_60 = *(undefined4 *)(param_1 + 0x48);
      uStack_5c = *(undefined4 *)(param_1 + 0x4c);
      uVar7 = FUN_1801e4340(&local_68);
      uVar8 = FUN_18001db50();
      FUN_180015b40(uVar8,4,"[%s@%d] Get thread[tid=%llu] sched param failed, return code: %d",
                    "CModuleRstDispatcher::PromotePriority",0x20f,uVar7,iVar6);
    }
  }
  return 0;
}

