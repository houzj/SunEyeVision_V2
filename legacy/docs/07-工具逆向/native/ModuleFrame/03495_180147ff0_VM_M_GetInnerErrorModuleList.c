
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_GetInnerErrorModuleList(undefined4 param_1,int *param_2)

{
  longlong *plVar1;
  longlong lVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  int iVar7;
  undefined1 *puVar8;
  int *piVar9;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined4 local_90;
  undefined1 *local_88;
  undefined1 local_78;
  undefined7 uStack_77;
  undefined8 local_68;
  ulonglong local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x147ff0  104  VM_M_GetInnerErrorModuleList */
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  cVar4 = FUN_18001dbc0(2);
  if (cVar4 != '\0') {
    uVar6 = FUN_18001db50();
    local_98 = 0xb61;
    local_90 = param_1;
    FUN_180015b40(uVar6,2,"[%s@%d] VM_M_GetInnerErrorModuleList(nNodeId=%d)",
                  "VM_M_GetInnerErrorModuleList");
  }
  memset(param_2,0,0x1594);
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar5 = FUN_18012f200();
  iVar7 = 0;
  local_60 = 0xf;
  local_68 = 0;
  local_78 = 0;
  if (0 < *param_2) {
    piVar9 = param_2 + 1;
    do {
      uVar6 = FUN_1800e3920(local_58,*piVar9);
      FUN_18001f7a0(&local_78,uVar6,0,0xffffffffffffffff);
      if (0xf < local_40) {
        operator_delete(local_58[0]);
      }
      FUN_18001f5e0(&local_78,&DAT_1802394dc);
      iVar7 = iVar7 + 1;
      piVar9 = piVar9 + 0x56;
    } while (iVar7 < *param_2);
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
  plVar3 = DAT_1802b2240;
  lVar2 = DAT_1802b2238;
  if (DAT_1802b2240 != (longlong *)0x0) {
    LOCK();
    *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
    UNLOCK();
  }
  if (lVar2 == 0) {
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar9 = (int *)((longlong)plVar3 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
  }
  else {
    iVar7 = *(int *)(lVar2 + 0x40);
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar9 = (int *)((longlong)plVar3 + 0xc);
        *piVar9 = *piVar9 + -1;
        UNLOCK();
        if (*piVar9 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    if (iVar7 < 3) {
      puVar8 = &local_78;
      if (0xf < local_60) {
        puVar8 = (undefined1 *)CONCAT71(uStack_77,local_78);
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
      local_98 = 0xb6d;
      local_90 = uVar5;
      local_88 = puVar8;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] return code: %x, error module: %s",
                    "VM_M_GetInnerErrorModuleList");
    }
  }
  if (0xf < local_60) {
    operator_delete((void *)CONCAT71(uStack_77,local_78));
  }
  return uVar5;
}

