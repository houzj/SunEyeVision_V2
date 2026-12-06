
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4 VM_M_GetModuleHandleByName(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  int iVar4;
  longlong lVar5;
  longlong *plVar6;
  char cVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  ulonglong uVar12;
  undefined1 auStack_a8 [32];
  undefined4 local_88;
  undefined8 *local_80;
  longlong local_78;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
                    /* 0x1362f0  111  VM_M_GetModuleHandleByName */
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  cVar7 = FUN_18001dbc0(0);
  if (cVar7 != '\0') {
    uVar9 = FUN_18001db50();
    local_88 = 0x585;
    local_80 = (undefined8 *)param_1;
    FUN_180015b40(uVar9,0,"[%s@%d] VM_M_GetModuleHandleByName(hModule=0x%x)",
                  "VM_M_GetModuleHandleByName");
  }
  uVar11 = 0;
  lVar5 = *param_2;
  uVar12 = uVar11;
  plVar1 = param_2;
  while (lVar5 != 0) {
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
    plVar6 = DAT_1802b2240;
    lVar5 = DAT_1802b2238;
    if (DAT_1802b2240 != (longlong *)0x0) {
      LOCK();
      *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
      UNLOCK();
    }
    if (lVar5 == 0) {
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar6 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
    }
    else {
      iVar4 = *(int *)(lVar5 + 0x40);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar6 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar2 = (int *)((longlong)plVar6 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      if (iVar4 < 1) {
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
        local_78 = *plVar1;
        local_80 = (undefined8 *)CONCAT44(local_80._4_4_,(int)uVar12);
        local_88 = 0x58a;
        FUN_180015b40(&DAT_1802b2230,0,"[%s@%d] ModuleNamePath[%d]=%s","VM_M_GetModuleHandleByName")
        ;
      }
    }
    uVar11 = uVar11 + 1;
    uVar12 = (ulonglong)((int)uVar12 + 1);
    plVar1 = param_2 + uVar11;
    lVar5 = param_2[uVar11];
  }
  if ((DAT_1802b3b28 & 1) == 0) {
    DAT_1802b3b28 = DAT_1802b3b28 | 1;
    atexit((_func_5014 *)&DAT_180202e90);
  }
  uVar8 = FUN_180129ca0();
  cVar7 = FUN_18001dbc0(0);
  if (cVar7 != '\0') {
    puVar10 = (undefined8 *)FUN_18008f870(local_68,uVar8);
    if (0xf < (ulonglong)puVar10[3]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    uVar9 = FUN_18001db50();
    local_88 = 0x58f;
    local_80 = puVar10;
    FUN_180015b40(uVar9,0,"[%s@%d] return code: %s","VM_M_GetModuleHandleByName");
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
  }
  return uVar8;
}

