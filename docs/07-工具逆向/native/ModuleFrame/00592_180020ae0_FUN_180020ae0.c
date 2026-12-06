
/* WARNING: Removing unreachable block (ram,0x000180020cc9) */
/* WARNING: Removing unreachable block (ram,0x000180020ccf) */
/* WARNING: Removing unreachable block (ram,0x000180020cdd) */
/* WARNING: Removing unreachable block (ram,0x000180020d27) */
/* WARNING: Removing unreachable block (ram,0x000180020d2d) */
/* WARNING: Removing unreachable block (ram,0x000180020d3b) */

undefined8 * FUN_180020ae0(undefined8 *param_1,longlong *param_2,undefined4 param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  HANDLE pvVar6;
  longlong *plVar7;
  undefined8 local_90;
  longlong *plStack_88;
  undefined8 local_80;
  longlong *plStack_78;
  longlong local_70;
  longlong lStack_68;
  undefined8 local_60;
  longlong lStack_58;
  undefined8 local_50;
  undefined8 uStack_48;
  
  FUN_18001f980();
  *param_1 = CBaseTopology::vftable;
  puVar5 = operator_new(0x128);
  if (puVar5 == (undefined8 *)0x0) {
    puVar5 = (undefined8 *)0x0;
  }
  else {
    FUN_18001dc50(puVar5);
    *puVar5 = CVirtualSourceNode::vftable;
    *(undefined4 *)(puVar5 + 6) = 1;
    *(undefined4 *)(puVar5 + 5) = param_3;
  }
  local_90 = 0;
  plStack_88 = (longlong *)0x0;
  FUN_180020f50(&local_90,puVar5);
  FUN_18001d870(param_1 + 1,&local_90);
  plVar2 = plStack_88;
  if (plStack_88 != (longlong *)0x0) {
    LOCK();
    plVar7 = plStack_88 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*plStack_88)(plStack_88);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_88 + 8))();
      }
    }
  }
  puVar5 = operator_new(0x130);
  if (puVar5 == (undefined8 *)0x0) {
    puVar5 = (undefined8 *)0x0;
  }
  else {
    FUN_18001dc50(puVar5);
    *puVar5 = CVirtualTargetNode::vftable;
    pvVar6 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    puVar5[0x25] = pvVar6;
    *(undefined4 *)(puVar5 + 6) = 2;
    *(undefined4 *)(puVar5 + 5) = param_3;
  }
  local_80 = 0;
  plStack_78 = (longlong *)0x0;
  FUN_180020fc0(&local_80,puVar5);
  FUN_18001d870(param_1 + 3,&local_80);
  plVar2 = plStack_78;
  if (plStack_78 != (longlong *)0x0) {
    LOCK();
    plVar7 = plStack_78 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*plStack_78)(plStack_78);
      LOCK();
      piVar1 = (int *)((longlong)plVar2 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_78 + 8))();
      }
    }
  }
  plVar2 = param_1 + 5;
  if (plVar2 != param_2) {
    FUN_180020e00(plVar2,*(undefined8 *)*param_2,(undefined8 *)*param_2);
  }
  local_50 = 0;
  uStack_48 = 0;
  uVar3 = param_1[3];
  if (param_1[4] != 0) {
    LOCK();
    piVar1 = (int *)(param_1[4] + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(&local_50,uVar3);
  FUN_18001dfd0(param_1[1],&local_50);
  plVar7 = *(longlong **)*plVar2;
  if (plVar7 != (longlong *)*plVar2) {
    do {
      lVar4 = plVar7[2];
      if (*(int *)(lVar4 + 0x20) == 0) {
        lStack_68 = plVar7[3];
        if (lStack_68 != 0) {
          LOCK();
          *(int *)(lStack_68 + 8) = *(int *)(lStack_68 + 8) + 1;
          UNLOCK();
        }
        local_70 = lVar4;
        FUN_18001dfd0(param_1[1],&local_70);
      }
      if (*(int *)(plVar7[2] + 0x50) == 0) {
        lStack_58 = param_1[4];
        local_60 = param_1[3];
        if (lStack_58 != 0) {
          LOCK();
          *(int *)(lStack_58 + 8) = *(int *)(lStack_58 + 8) + 1;
          UNLOCK();
        }
        FUN_18001dfd0(plVar7[2],&local_60);
      }
      plVar7 = (longlong *)*plVar7;
    } while (plVar7 != (longlong *)*plVar2);
  }
  return param_1;
}

