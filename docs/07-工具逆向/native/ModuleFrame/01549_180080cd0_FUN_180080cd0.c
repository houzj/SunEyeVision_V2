
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined8 FUN_180080cd0(longlong param_1,undefined4 param_2,longlong *param_3)

{
  longlong *plVar1;
  bool bVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  undefined8 uVar7;
  longlong *plVar8;
  double dVar9;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined4 local_a0;
  undefined8 local_98;
  longlong *local_88;
  longlong local_80;
  undefined8 local_78;
  longlong local_70;
  undefined8 local_68;
  longlong local_60 [3];
  longlong *local_48;
  ulonglong local_40;
  
  local_78 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_88 = param_3;
  if (*(char *)(param_1 + 0x110) == '\0') {
    FUN_180080050();
  }
  bVar2 = true;
  uVar5 = FUN_1800811f0(param_1);
  lVar6 = FUN_180081150(param_1,param_2);
  cVar3 = FUN_18001dbc0(0);
  if (cVar3 != '\0') {
    uVar7 = FUN_18001db50();
    local_a8 = 0xf7;
    local_a0 = param_2;
    local_98 = uVar5;
    FUN_180015b40(uVar7,0,"[%s@%d] Add delay %dms task with event %p","CDelayQueue::AddTask");
  }
  local_80 = param_1;
  iVar4 = _Mtx_lock(param_1);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  if (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30)) {
    dVar9 = (double)*(longlong *)(param_1 + 0xf0) * _DAT_18023a6b0;
    bVar2 = true;
    if ((double)CONCAT44((uint)((ulonglong)dVar9 >> 0x20) ^ _UNK_18023a7c4,
                         SUB84(dVar9,0) ^ _DAT_18023a7c0) <
        (double)(lVar6 - **(longlong **)(param_1 + 0x28))) {
      bVar2 = false;
    }
  }
  local_48 = (longlong *)0x0;
  plVar1 = (longlong *)param_3[3];
  local_70 = lVar6;
  local_68 = uVar5;
  if (plVar1 == (longlong *)0x0) {
    local_48 = (longlong *)0x0;
  }
  else {
    if (plVar1 == param_3) {
      plVar8 = local_60;
    }
    else {
      plVar8 = (longlong *)0x0;
    }
    local_48 = (longlong *)(**(code **)*plVar1)(plVar1,plVar8);
  }
  FUN_180081890(param_1 + 0x28,&local_70);
  if (*(longlong *)(param_1 + 0x28) != *(longlong *)(param_1 + 0x30)) {
    FUN_180082520(*(longlong *)(param_1 + 0x28),*(longlong *)(param_1 + 0x30) + -0x30,
                  *(undefined1 *)(param_1 + 0x40));
  }
  if (local_48 != (longlong *)0x0) {
    (**(code **)(*local_48 + 0x20))
              (local_48,CONCAT71((int7)((ulonglong)local_60 >> 8),local_48 != local_60));
    local_48 = (longlong *)0x0;
  }
  iVar4 = _Mtx_unlock(param_1);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  if (bVar2) {
    FUN_1800810b0(param_1);
  }
  plVar1 = (longlong *)param_3[3];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_3);
    param_3[3] = 0;
  }
  plVar1 = (longlong *)param_3[3];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_3);
    param_3[3] = 0;
  }
  return uVar5;
}

