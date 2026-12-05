
ulonglong FUN_1805ea240(longlong param_1,undefined8 param_2,undefined8 param_3,longlong *param_4,
                       undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
                       longlong *param_9,undefined8 param_10)

{
  int *piVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined8 *puVar7;
  char cVar8;
  uint uVar9;
  ulonglong uVar10;
  undefined8 uVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong lStack_40;
  longlong *plStack_38;
  longlong lStack_30;
  longlong *plStack_28;
  
  uVar10 = FUN_1805dbb10();
  if (((int)uVar10 == 0) && (uVar10 = FUN_1805ea050(param_1,param_3), (int)uVar10 == 0)) {
    plVar12 = *(longlong **)*param_4;
    if (plVar12 != (longlong *)*param_4) {
      do {
        FUN_1805dd580(param_1,&lStack_40,(int)plVar12[4]);
        lVar5 = lStack_40;
        if (lStack_40 == 0) {
          cVar8 = FUN_18057a5b0(4);
          if (cVar8 != '\0') {
            uVar11 = FUN_18057a310();
            FUN_18057a4b0(uVar11,4,&UNK_1807d7230,&UNK_1807d9eb8,0x1af0,(int)plVar12[4]);
          }
          plVar12 = plStack_38;
          if (plStack_38 != (longlong *)0x0) {
            LOCK();
            plVar13 = plStack_38 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            if ((int)*plVar13 == 0) {
              (**(code **)*plStack_38)(plStack_38);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_38 + 8))();
              }
            }
          }
          return 0xe0000001;
        }
        plVar13 = *(longlong **)plVar12[5];
        if (plVar13 != (longlong *)plVar12[5]) {
          do {
            FUN_1806a3820(lVar5,(int)plVar13[2]);
            plVar13 = (longlong *)*plVar13;
          } while (plVar13 != (longlong *)plVar12[5]);
        }
        plVar13 = plStack_38;
        if (plStack_38 != (longlong *)0x0) {
          LOCK();
          plVar6 = plStack_38 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plStack_38)(plStack_38);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_38 + 8))();
            }
          }
        }
        if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
          plVar13 = (longlong *)plVar12[2];
          if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
            cVar8 = *(char *)(*plVar13 + 0x19);
            plVar12 = plVar13;
            plVar13 = (longlong *)*plVar13;
            while (cVar8 == '\0') {
              cVar8 = *(char *)(*plVar13 + 0x19);
              plVar12 = plVar13;
              plVar13 = (longlong *)*plVar13;
            }
          }
          else {
            cVar8 = *(char *)(plVar12[1] + 0x19);
            plVar6 = (longlong *)plVar12[1];
            plVar13 = plVar12;
            while ((plVar12 = plVar6, cVar8 == '\0' && (plVar13 == (longlong *)plVar12[2]))) {
              cVar8 = *(char *)(plVar12[1] + 0x19);
              plVar6 = (longlong *)plVar12[1];
              plVar13 = plVar12;
            }
          }
        }
      } while (plVar12 != (longlong *)*param_4);
    }
    uVar9 = FUN_180698770(param_1 + 0x7d490,param_5);
    uVar10 = (ulonglong)uVar9;
    if (uVar9 == 0) {
      uVar10 = FUN_1805eae70(param_1,param_8);
      if ((int)uVar10 == 0) {
        puVar2 = (undefined8 *)*param_9;
        puVar3 = (undefined8 *)*puVar2;
        while (puVar3 != puVar2) {
          FUN_1805d6520(param_1,&lStack_30,*(undefined4 *)(puVar3 + 4));
          if (lStack_30 != 0) {
            FUN_180657f10(lStack_30,puVar3 + 5);
          }
          plVar12 = plStack_28;
          if (plStack_28 != (longlong *)0x0) {
            LOCK();
            plVar13 = plStack_28 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            if ((int)*plVar13 == 0) {
              (**(code **)*plStack_28)(plStack_28);
              LOCK();
              piVar1 = (int *)((longlong)plVar12 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_28 + 8))();
              }
            }
          }
          if (*(char *)((longlong)puVar3 + 0x19) == '\0') {
            puVar4 = (undefined8 *)puVar3[2];
            if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
              cVar8 = *(char *)((longlong)*puVar4 + 0x19);
              puVar3 = puVar4;
              puVar4 = (undefined8 *)*puVar4;
              while (cVar8 == '\0') {
                cVar8 = *(char *)((longlong)*puVar4 + 0x19);
                puVar3 = puVar4;
                puVar4 = (undefined8 *)*puVar4;
              }
            }
            else {
              cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
              puVar7 = (undefined8 *)puVar3[1];
              puVar4 = puVar3;
              while ((puVar3 = puVar7, cVar8 == '\0' && (puVar4 == (undefined8 *)puVar3[2]))) {
                cVar8 = *(char *)((longlong)puVar3[1] + 0x19);
                puVar7 = (undefined8 *)puVar3[1];
                puVar4 = puVar3;
              }
            }
          }
        }
        uVar10 = FUN_1805f9d60(param_1,param_10);
        if (((int)uVar10 == 0) && (uVar10 = FUN_1805ea5a0(param_1,param_6), (int)uVar10 == 0)) {
          uVar10 = FUN_1805eab10(param_1,param_7);
        }
      }
    }
    else {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
        uVar11 = FUN_18057a310();
        FUN_18057a4b0(uVar11,4,&UNK_1807d9e90,&UNK_1807d9eb8,0x1b00);
      }
    }
  }
  return uVar10;
}

