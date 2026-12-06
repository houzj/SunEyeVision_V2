
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800ce8d0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  char cVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  undefined1 *puVar11;
  undefined1 auStack_c8 [32];
  undefined4 local_a8;
  undefined1 *local_a0;
  longlong local_98;
  longlong *local_90;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  longlong local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  undefined8 local_50;
  ulonglong local_48;
  undefined1 local_40;
  undefined7 uStack_3f;
  undefined8 local_30;
  ulonglong local_28;
  ulonglong local_20;
  
  local_88 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  puVar4 = *(undefined8 **)(param_1 + 8);
  for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
    uVar3 = *(undefined4 *)(puVar5 + 2);
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_18010ab20(&DAT_1802b2890,&local_98,uVar3);
    lVar6 = local_98;
    if (local_98 != 0) {
      uVar9 = FUN_18001ec90(local_98,&local_40);
      uVar10 = FUN_18001ec50(lVar6,&local_60);
      local_a8 = uVar3;
      FUN_1800f8cc0(puVar5[3],&local_80,uVar10,uVar9);
      if (0xf < local_48) {
        operator_delete((void *)CONCAT71(uStack_5f,local_60));
      }
      local_48 = 0xf;
      local_50 = 0;
      local_60 = 0;
      if (0xf < local_28) {
        operator_delete((void *)CONCAT71(uStack_3f,local_40));
      }
      local_28 = 0xf;
      local_30 = 0;
      local_40 = 0;
      if (local_70 == 0) {
        if (0xf < local_68) {
          operator_delete((void *)CONCAT71(uStack_7f,local_80));
        }
        local_68 = 0xf;
        local_70 = 0;
        local_80 = 0;
      }
      else {
        cVar8 = FUN_18001dbc0(2);
        if (cVar8 != '\0') {
          puVar11 = &local_80;
          if (0xf < local_68) {
            puVar11 = (undefined1 *)CONCAT71(uStack_7f,local_80);
          }
          uVar9 = FUN_18001db50();
          local_a8 = 0x60a;
          local_a0 = puVar11;
          FUN_180015b40(uVar9,2,"[%s@%d] %s","CModuleRstCache::DumpMemoryInfo");
        }
        if (0xf < local_68) {
          operator_delete((void *)CONCAT71(uStack_7f,local_80));
        }
      }
    }
    plVar7 = local_90;
    if (local_90 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_90 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_90)(local_90);
        LOCK();
        piVar2 = (int *)((longlong)plVar7 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_90 + 8))();
        }
      }
    }
  }
  return;
}

