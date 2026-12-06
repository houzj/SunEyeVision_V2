
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_18003f840(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  longlong lVar6;
  undefined8 uVar7;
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
  
  local_78 = *(undefined4 *)(param_1 + 8);
  uStack_74 = *(undefined4 *)(param_1 + 0xc);
  uStack_70 = *(undefined4 *)(param_1 + 0x10);
  uStack_6c = *(undefined4 *)(param_1 + 0x14);
  local_res10[0] = 0;
  local_res8[0] = 0;
  iVar5 = FUN_1801e42d0(&local_78,local_res10,local_res8);
  if (iVar5 == 0) {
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
    plVar3 = DAT_1802b2240;
    lVar6 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar6 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
    else {
      iVar5 = *(int *)(lVar6 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      if (iVar5 < 2) {
        local_58 = *(undefined4 *)(param_1 + 8);
        uStack_54 = *(undefined4 *)(param_1 + 0xc);
        uStack_50 = *(undefined4 *)(param_1 + 0x10);
        uStack_4c = *(undefined4 *)(param_1 + 0x14);
        lVar6 = FUN_1801e4340(&local_58);
        if (lVar6 == 0) {
          lVar6 = *(longlong *)(param_1 + 0x18);
        }
        else {
          *(longlong *)(param_1 + 0x18) = lVar6;
        }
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
        FUN_180015b40(&DAT_1802b2230,1,
                      "[%s@%d] Set thread[tid=%d] sched param: policy=%d, priority=%d",
                      "CConcurrentWorkThread::PromotePriority",0x82,lVar6,local_res10[0],
                      local_res8[0]);
      }
    }
    local_48 = *(undefined4 *)(param_1 + 8);
    uStack_44 = *(undefined4 *)(param_1 + 0xc);
    uStack_40 = *(undefined4 *)(param_1 + 0x10);
    uStack_3c = *(undefined4 *)(param_1 + 0x14);
    iVar5 = FUN_1801e5c50(&local_48,local_res10[0],local_res8);
    if (iVar5 == 0) {
      return 1;
    }
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      local_38 = *(undefined4 *)(param_1 + 8);
      uStack_34 = *(undefined4 *)(param_1 + 0xc);
      uStack_30 = *(undefined4 *)(param_1 + 0x10);
      uStack_2c = *(undefined4 *)(param_1 + 0x14);
      lVar6 = FUN_1801e4340(&local_38);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(param_1 + 0x18);
      }
      else {
        *(longlong *)(param_1 + 0x18) = lVar6;
      }
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Set thread[tid=%d] sched param failed, return code: %d",
                    "CConcurrentWorkThread::PromotePriority",0x87,lVar6,iVar5);
      return 0;
    }
  }
  else {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      local_68 = *(undefined4 *)(param_1 + 8);
      uStack_64 = *(undefined4 *)(param_1 + 0xc);
      uStack_60 = *(undefined4 *)(param_1 + 0x10);
      uStack_5c = *(undefined4 *)(param_1 + 0x14);
      lVar6 = FUN_1801e4340(&local_68);
      if (lVar6 == 0) {
        lVar6 = *(longlong *)(param_1 + 0x18);
      }
      else {
        *(longlong *)(param_1 + 0x18) = lVar6;
      }
      uVar7 = FUN_18001db50();
      FUN_180015b40(uVar7,4,"[%s@%d] Get thread[tid=%d] sched param failed, return code: %d",
                    "CConcurrentWorkThread::PromotePriority",0x7c,lVar6,iVar5);
    }
  }
  return 0;
}

