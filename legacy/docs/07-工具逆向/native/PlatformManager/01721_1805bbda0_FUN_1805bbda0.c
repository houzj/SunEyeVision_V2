
undefined8 FUN_1805bbda0(longlong param_1,char param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  int iVar5;
  char cVar6;
  longlong lVar7;
  undefined8 *puVar8;
  undefined1 uVar9;
  undefined8 uVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  int aiStackX_8 [2];
  int *piStackX_18;
  undefined8 *puStackX_20;
  undefined8 *puStack_38;
  undefined8 uStack_30;
  
  if (((*(char *)(param_1 + 0x7d) == '\x01') || (*(char *)(param_1 + 0x7c) == '\x01')) ||
     (*(longlong *)(param_1 + 0x20) == 0)) {
    uVar10 = 0;
  }
  else {
    if (param_2 != '\0') {
      uStack_30 = 0;
      puStack_38 = (undefined8 *)FUN_18058c5d0(param_1,0,0);
      uVar10 = FUN_1805d32d0();
      FUN_1805dd720(uVar10,&puStack_38);
      lVar3 = param_1 + 0x250;
      if (lVar3 != 0) {
        EnterCriticalSection(lVar3);
      }
      plVar4 = (longlong *)(param_1 + 0x278);
      FUN_180596ba0(plVar4);
      puVar15 = puStack_38;
      for (puVar16 = (undefined8 *)*puStack_38; puVar16 != puVar15; puVar16 = (undefined8 *)*puVar16
          ) {
        aiStackX_8[0] = (**(code **)(*(longlong *)puVar16[2] + 0xf0))();
        lVar7 = puVar16[2];
        puVar8 = (undefined8 *)*plVar4;
        cVar6 = *(char *)((longlong)puVar8[1] + 0x19);
        puVar14 = puVar8;
        puVar13 = (undefined8 *)puVar8[1];
        while (cVar6 == '\0') {
          if (*(int *)((longlong)puVar13 + 0x1c) < aiStackX_8[0]) {
            puVar12 = (undefined8 *)puVar13[2];
            puVar13 = puVar14;
          }
          else {
            puVar12 = (undefined8 *)*puVar13;
          }
          puVar14 = puVar13;
          puVar13 = puVar12;
          cVar6 = *(char *)((longlong)puVar12 + 0x19);
        }
        if ((puVar14 == puVar8) || (aiStackX_8[0] < *(int *)((longlong)puVar14 + 0x1c))) {
          piStackX_18 = aiStackX_8;
          lVar11 = FUN_1805bf200(plVar4,puVar13,&piStackX_18);
          FUN_1805bf230(plVar4,&puStackX_20,puVar14,lVar11 + 0x1c,lVar11);
          puVar14 = puStackX_20;
        }
        uVar9 = (**(code **)(*(longlong *)(lVar7 + 0x218) + 0x18))(lVar7 + 0x218);
        *(undefined1 *)(puVar14 + 4) = uVar9;
      }
      if (lVar3 != 0) {
        LeaveCriticalSection(lVar3);
      }
      puVar16 = (undefined8 *)*puVar15;
      *puVar15 = puVar15;
      puVar15[1] = puVar15;
      if (puVar16 != puVar15) {
        do {
          puVar8 = (undefined8 *)*puVar16;
          plVar4 = (longlong *)puVar16[3];
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar4 + 1;
            lVar3 = *plVar1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar15 = puStack_38;
            if ((int)lVar3 == 1) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar2 = (int *)((longlong)plVar4 + 0xc);
              iVar5 = *piVar2;
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar15 = puStack_38;
              if (iVar5 == 1) {
                (**(code **)(*plVar4 + 8))(plVar4);
                puVar15 = puStack_38;
              }
            }
          }
          __3_YAXPEAX_Z(puVar16);
          puVar16 = puVar8;
        } while (puVar8 != puVar15);
      }
      __3_YAXPEAX_Z(puVar15);
    }
    uVar10 = 1;
  }
  return uVar10;
}

