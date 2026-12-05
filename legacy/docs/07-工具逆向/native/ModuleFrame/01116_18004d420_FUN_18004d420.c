
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018004d5c9) */
/* WARNING: Removing unreachable block (ram,0x00018004d5d4) */
/* WARNING: Removing unreachable block (ram,0x00018004d5e5) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18004d420(undefined8 param_1,longlong *param_2,undefined8 param_3,HANDLE param_4,
                 HANDLE param_5,int *param_6,int param_7,int *param_8,undefined4 param_9)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  BOOL BVar4;
  void *_Dst;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined4 uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_588 [32];
  undefined1 *local_568;
  char *local_560;
  undefined8 *local_558;
  int *local_548;
  longlong *local_540;
  undefined8 local_538;
  undefined4 local_530;
  int *local_528;
  longlong lStack_520;
  void *local_518;
  HANDLE local_510;
  HANDLE local_508;
  int *local_500;
  HANDLE local_4f8;
  longlong *local_4f0;
  undefined8 local_4e8;
  undefined8 local_4e0;
  undefined8 local_4d8;
  undefined1 local_4d0;
  undefined7 uStack_4cf;
  undefined8 local_4c0;
  ulonglong local_4b8;
  void *local_4b0 [3];
  ulonglong local_498;
  void *local_490 [3];
  ulonglong local_478;
  void *local_470 [3];
  ulonglong local_458;
  char local_448 [1024];
  ulonglong local_48;
  
  local_4d8 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_588;
  local_508 = param_5;
  local_548 = param_6;
  local_528 = param_6;
  local_500 = param_8;
  local_530 = param_9;
  local_448[0] = '\0';
  local_540 = param_2;
  local_538 = param_1;
  local_510 = param_4;
  local_4f8 = param_4;
  local_4f0 = param_2;
  local_4e8 = param_3;
  local_4e0 = param_1;
  memset(local_448 + 1,0,0x3ff);
  sprintf_s(local_448,0x400,"[Loop(%d)]: ");
  lVar8 = 0;
  *param_8 = 0;
  local_518 = (void *)0x0;
  if (((param_4 == (HANDLE)0x0) || (param_5 == (HANDLE)0x0)) || (param_6 == (int *)0x0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_560 = local_448;
      local_568 = (undefined1 *)CONCAT44(local_568._4_4_,0xaf2);
      FUN_180015b40(uVar5,4,"[%s@%d] %s Invalid parameters","CControlDelegate::LoadLoopsData");
    }
    *param_8 = -0x1fffffff;
  }
  else {
    _Dst = operator_new(0x61198);
    local_518 = _Dst;
    memset(_Dst,0,0x61198);
    local_4b8 = 0xf;
    local_4c0 = 0;
    local_4d0 = 0;
    lVar10 = lVar8;
    if (local_448[0] != '\0') {
      lVar9 = -1;
      do {
        lVar1 = lVar9 + 1;
        lVar10 = lVar9 + 1;
        lVar9 = lVar9 + 1;
      } while (local_448[lVar1] != '\0');
    }
    FUN_180006300(&local_4d0,local_448,lVar10);
    lStack_520 = param_2[1];
    local_528 = (int *)*param_2;
    if (lStack_520 != 0) {
      LOCK();
      *(int *)(lStack_520 + 8) = *(int *)(lStack_520 + 8) + 1;
      UNLOCK();
    }
    uVar7 = local_530;
    local_560 = (char *)FUN_1800615c0(local_538);
    local_558 = (undefined8 *)CONCAT44(local_558._4_4_,uVar7);
    local_568 = &local_4d0;
    iVar3 = FUN_1800558a0(extraout_XMM0_Da,&local_528,local_4e8,_Dst);
    *param_8 = iVar3;
    if (0xf < local_4b8) {
      operator_delete((void *)CONCAT71(uStack_4cf,local_4d0));
    }
    if (*param_8 == 0) {
      if ((DAT_1802b4580 & 1) == 0) {
        DAT_1802b4580 = DAT_1802b4580 | 1;
        DAT_1802b45a0 = 0xf;
        _DAT_1802b4598 = 0;
        DAT_1802b4588._0_1_ = 0;
        FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0);
        atexit(FUN_180203600);
      }
      puVar6 = &DAT_1802b4588;
      if (0xf < DAT_1802b45a0) {
        puVar6 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
      }
      *(undefined8 **)((longlong)_Dst + 0x610d8) = puVar6;
      iVar3 = FUN_1800add60(*local_540,_Dst);
      *param_8 = iVar3;
      if ((iVar3 != 0) && (cVar2 = FUN_18001dbc0(4), cVar2 != '\0')) {
        puVar6 = (undefined8 *)FUN_18008f870(local_470,*param_8);
        if (0xf < (ulonglong)puVar6[3]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        uVar5 = FUN_18001db50();
        local_560 = local_448;
        local_568 = (undefined1 *)CONCAT44(local_568._4_4_,0xb0f);
        local_558 = puVar6;
        FUN_180015b40(uVar5,4,"[%s@%d] %s Call #LoadModuleData# failed, error code=%s",
                      "CControlDelegate::LoadLoopsData");
        if (0xf < local_458) {
          operator_delete(local_470[0]);
        }
      }
    }
    else {
      cVar2 = FUN_18001dbc0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18001db50();
        local_560 = local_448;
        local_568 = (undefined1 *)CONCAT44(local_568._4_4_,0xb07);
        FUN_180015b40(uVar5,4,"[%s@%d] %s Prepare module data failed",
                      "CControlDelegate::LoadLoopsData");
      }
    }
    param_6 = local_548;
    if (_Dst != (void *)0x0) {
      if ((*(int *)((longlong)_Dst + 0x58488) == 1) &&
         (iVar3 = *(int *)((longlong)_Dst + 0x58490), 0 < (longlong)iVar3)) {
        puVar6 = (undefined8 *)((longlong)_Dst + 0x585a0);
        do {
          if (0x7f < lVar8) break;
          operator_delete((void *)*puVar6);
          lVar8 = lVar8 + 1;
          puVar6 = puVar6 + 0x23;
        } while (lVar8 < iVar3);
      }
      operator_delete(_Dst);
    }
    param_5 = local_508;
    if (*param_8 == 0) goto LAB_18004d8aa;
  }
  BVar4 = SetEvent(param_5);
  if (BVar4 == 0) {
    GetLastError();
  }
LAB_18004d8aa:
  LOCK();
  iVar3 = *param_6;
  *param_6 = *param_6 + 1;
  UNLOCK();
  if ((iVar3 + 1 == param_7) && (BVar4 = SetEvent(local_510), BVar4 == 0)) {
    GetLastError();
  }
  cVar2 = FUN_18001dbc0(2);
  if (cVar2 != '\0') {
    puVar6 = (undefined8 *)FUN_18008f870(local_4b0,*param_8);
    if (0xf < (ulonglong)puVar6[3]) {
      puVar6 = (undefined8 *)*puVar6;
    }
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    local_560 = local_448;
    local_568 = (undefined1 *)CONCAT44(local_568._4_4_,0xb2f);
    local_558 = puVar6;
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Load module data finished, error code=%s",
                  "CControlDelegate::LoadLoopsData");
    if (0xf < local_498) {
      operator_delete(local_4b0[0]);
    }
  }
  uVar5 = FUN_1800dab80(local_490,L"IMVSLoopControl");
  FUN_18004ed40(local_538,uVar5,*(undefined4 *)(*local_540 + 0x2c),*param_8);
  if (0xf < local_478) {
    operator_delete(local_490[0]);
  }
  return *param_8;
}

