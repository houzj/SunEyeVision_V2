
undefined8 FUN_1805f7550(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong *plVar10;
  char cVar11;
  undefined8 uVar12;
  longlong lStack_30;
  longlong *plStack_28;
  
  uVar12 = 0xfffffffffffffffe;
  puVar5 = (undefined8 *)*param_2;
  puVar6 = (undefined8 *)*puVar5;
  while (puVar6 != puVar5) {
    FUN_1805d6520(param_1,&lStack_30,*(undefined4 *)(puVar6 + 4));
    lVar9 = lStack_30;
    if (lStack_30 == 0) {
      cVar11 = FUN_18057a5b0(4);
      if (cVar11 != '\0') {
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          uRam0000000180879368 = 0;
          uRam0000000180879370 = 0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        FUN_18057a4b0(0x180879360,4,&UNK_1807cd220,&UNK_1807dbfb8,0x25de,*(undefined4 *)(puVar6 + 4)
                      ,uVar12);
      }
    }
    else {
      puVar8 = puVar6 + 5;
      lVar3 = lStack_30 + 0x1d8;
      if (lVar3 != 0) {
        EnterCriticalSection(lVar3);
      }
      puVar4 = (undefined8 *)(lVar9 + 0x200);
      if (puVar4 != puVar8) {
        uVar7 = *puVar4;
        *puVar4 = *puVar8;
        *puVar8 = uVar7;
        uVar7 = *(undefined8 *)(lVar9 + 0x208);
        *(undefined8 *)(lVar9 + 0x208) = puVar6[6];
        puVar6[6] = uVar7;
      }
      if (lVar3 != 0) {
        LeaveCriticalSection(lVar3);
      }
    }
    plVar10 = plStack_28;
    if (plStack_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_28)(plStack_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar10 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_28 + 8))();
        }
      }
    }
    if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
      puVar8 = (undefined8 *)puVar6[2];
      if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
        cVar11 = *(char *)((longlong)*puVar8 + 0x19);
        puVar6 = puVar8;
        puVar8 = (undefined8 *)*puVar8;
        while (cVar11 == '\0') {
          cVar11 = *(char *)((longlong)*puVar8 + 0x19);
          puVar6 = puVar8;
          puVar8 = (undefined8 *)*puVar8;
        }
      }
      else {
        cVar11 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar4 = (undefined8 *)puVar6[1];
        puVar8 = puVar6;
        while ((puVar6 = puVar4, cVar11 == '\0' && (puVar8 == (undefined8 *)puVar6[2]))) {
          cVar11 = *(char *)((longlong)puVar6[1] + 0x19);
          puVar4 = (undefined8 *)puVar6[1];
          puVar8 = puVar6;
        }
      }
    }
  }
  return 0;
}

