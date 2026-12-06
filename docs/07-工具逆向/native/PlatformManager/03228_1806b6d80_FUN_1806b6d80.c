
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b6d80(longlong *param_1,undefined4 param_2,longlong *param_3)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  longlong *plVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  undefined1 *puVar10;
  undefined8 *puVar11;
  undefined4 uVar12;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  int iStack_90;
  undefined4 uStack_88;
  longlong *plStack_80;
  undefined8 uStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  uStack_88 = param_2;
  (**(code **)(*param_3 + 0x20))(param_3);
  plStack_80 = param_1;
  if (param_1 != (longlong *)0x0) {
    *(undefined1 *)(param_1 + 9) = 1;
    EnterCriticalSection(param_1 + 4);
  }
  plVar6 = (longlong *)(**(code **)(*param_3 + 0x28))(param_3);
  if (plVar6 == (longlong *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_98 = 0x1fb;
      FUN_18057a4b0(uVar7,4,&UNK_1807ed5d0,&UNK_1807eda90);
    }
    if (param_1 != (longlong *)0x0) {
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
    }
  }
  else {
    plVar8 = (longlong *)(**(code **)(*param_1 + 0x28))(param_1);
    if (plVar8 == (longlong *)0x0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar7 = FUN_18057a310();
        uStack_98 = 0x202;
        FUN_18057a4b0(uVar7,4,&UNK_1807eda78,&UNK_1807eda90);
      }
      LeaveCriticalSection(param_1 + 4);
      *(undefined1 *)(param_1 + 9) = 0;
    }
    else {
      if (plVar8 != plVar6) {
        (**(code **)(*plVar6 + 0x30))(plVar6);
        FUN_180573210(plVar6,plVar8);
      }
      puVar2 = (undefined8 *)param_1[2];
      puVar11 = (undefined8 *)*puVar2;
      while (puVar11 != puVar2) {
        puVar9 = (undefined8 *)__2_YAPEAX_K_Z();
        if (puVar9 != (undefined8 *)0x0) {
          *puVar9 = 0xffffffffffffffff;
          puVar9[1] = 0;
          puVar9[5] = 0xf;
          puVar9[4] = 0;
          *(undefined1 *)(puVar9 + 2) = 0;
          puVar9[7] = 0;
          puVar9[6] = 0x20000;
        }
        uStack_78 = 0;
        plStack_70 = (longlong *)0x0;
        uVar12 = FUN_1806b8c20(&uStack_78,puVar9);
        FUN_1806b7280(uVar12,&uStack_60,param_2,puVar11 + 4);
        puVar10 = &uStack_60;
        if (0xf < uStack_48) {
          puVar10 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
        }
        iVar5 = FUN_1806aafb0(uStack_78,puVar10,puVar11[8]);
        if (iVar5 != 0) {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar7 = FUN_18057a310();
            uStack_98 = 0x20f;
            iStack_90 = iVar5;
            FUN_18057a4b0(uVar7,4,&UNK_1807eda48,&UNK_1807eda90);
          }
          if (0xf < uStack_48) {
            __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
          }
          plVar6 = plStack_70;
          uStack_48 = 0xf;
          uStack_50 = 0;
          uStack_60 = 0;
          if (plStack_70 != (longlong *)0x0) {
            LOCK();
            plVar8 = plStack_70 + 1;
            *(int *)plVar8 = (int)*plVar8 + -1;
            UNLOCK();
            param_1 = plStack_80;
            if ((int)*plVar8 == 0) {
              (**(code **)*plStack_70)(plStack_70);
              LOCK();
              piVar1 = (int *)((longlong)plVar6 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              param_1 = plStack_80;
              if (*piVar1 == 0) {
                (**(code **)(*plStack_70 + 8))();
                param_1 = plStack_80;
              }
            }
          }
          if (param_1 != (longlong *)0x0) {
            LeaveCriticalSection(param_1 + 4);
            *(undefined1 *)(param_1 + 9) = 0;
          }
          goto code_r0x0001806b70f7;
        }
        FUN_1806b7380(param_3,puVar11 + 4,&uStack_78);
        if (0xf < uStack_48) {
          __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
        }
        plVar6 = plStack_70;
        uStack_48 = 0xf;
        uStack_50 = 0;
        uStack_60 = 0;
        if (plStack_70 != (longlong *)0x0) {
          LOCK();
          plVar8 = plStack_70 + 1;
          *(int *)plVar8 = (int)*plVar8 + -1;
          UNLOCK();
          param_1 = plStack_80;
          if ((int)*plVar8 == 0) {
            (**(code **)*plStack_70)(plStack_70);
            LOCK();
            piVar1 = (int *)((longlong)plVar6 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            param_1 = plStack_80;
            if (*piVar1 == 0) {
              (**(code **)(*plStack_70 + 8))();
              param_1 = plStack_80;
            }
          }
        }
        param_2 = uStack_88;
        if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
          puVar9 = (undefined8 *)puVar11[2];
          if (*(char *)((longlong)puVar9 + 0x19) == '\0') {
            cVar4 = *(char *)((longlong)*puVar9 + 0x19);
            puVar11 = puVar9;
            puVar9 = (undefined8 *)*puVar9;
            while (cVar4 == '\0') {
              cVar4 = *(char *)((longlong)*puVar9 + 0x19);
              puVar11 = puVar9;
              puVar9 = (undefined8 *)*puVar9;
            }
          }
          else {
            cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
            puVar3 = (undefined8 *)puVar11[1];
            puVar9 = puVar11;
            while ((puVar11 = puVar3, cVar4 == '\0' && (puVar9 == (undefined8 *)puVar11[2]))) {
              cVar4 = *(char *)((longlong)puVar11[1] + 0x19);
              puVar3 = (undefined8 *)puVar11[1];
              puVar9 = puVar11;
            }
          }
        }
      }
      if (param_1 != (longlong *)0x0) {
        LeaveCriticalSection(param_1 + 4);
        *(undefined1 *)(param_1 + 9) = 0;
      }
    }
  }
code_r0x0001806b70f7:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_b8);
  return;
}

