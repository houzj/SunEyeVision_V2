
void FUN_1806b65e0(longlong param_1,undefined8 *param_2,char param_3)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  longlong *plVar9;
  undefined1 auStack_40 [16];
  longlong *plStack_30;
  
  if (param_3 == '\0') {
    FUN_1806b6480();
  }
  else {
    if (param_1 != 0) {
      *(undefined1 *)(param_1 + 0x48) = 1;
      EnterCriticalSection(param_1 + 0x20);
    }
    plVar8 = (longlong *)**(longlong **)(param_1 + 0x10);
    if (plVar8 != *(longlong **)(param_1 + 0x10)) {
      do {
        plVar9 = plVar8 + 4;
        puVar7 = param_2;
        if (0xf < (ulonglong)param_2[3]) {
          puVar7 = (undefined8 *)*param_2;
        }
        lVar4 = FUN_1805820d0(plVar9,puVar7,0,param_2[2]);
        if (lVar4 == -1) {
          if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
            plVar9 = (longlong *)plVar8[2];
            if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
              cVar3 = *(char *)(*plVar9 + 0x19);
              plVar8 = plVar9;
              plVar9 = (longlong *)*plVar9;
              while (cVar3 == '\0') {
                cVar3 = *(char *)(*plVar9 + 0x19);
                plVar8 = plVar9;
                plVar9 = (longlong *)*plVar9;
              }
            }
            else {
              cVar3 = *(char *)(plVar8[1] + 0x19);
              plVar2 = (longlong *)plVar8[1];
              plVar9 = plVar8;
              while ((plVar8 = plVar2, cVar3 == '\0' && (plVar9 == (longlong *)plVar8[2]))) {
                cVar3 = *(char *)(plVar8[1] + 0x19);
                plVar2 = (longlong *)plVar8[1];
                plVar9 = plVar8;
              }
            }
          }
        }
        else {
          cVar3 = FUN_18057a5b0(2);
          if (cVar3 != '\0') {
            if (0xf < (ulonglong)plVar8[7]) {
              plVar9 = (longlong *)*plVar9;
            }
            uVar5 = func_0x000180577f10(param_2);
            uVar6 = FUN_18057a310();
            FUN_18057a4b0(uVar6,2,&UNK_1807ed928,&UNK_1807ed960,0x185,plVar9,uVar5);
          }
          plVar9 = (longlong *)plVar8[9];
          plVar8[9] = 0;
          plVar8[8] = 0;
          plStack_30 = plVar9;
          if (plVar9 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar9 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar9)(plVar9);
              LOCK();
              piVar1 = (int *)((longlong)plVar9 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plStack_30 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
            plVar9 = (longlong *)plVar8[2];
            if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
              cVar3 = *(char *)(*plVar9 + 0x19);
              plVar8 = plVar9;
              plVar9 = (longlong *)*plVar9;
              while (cVar3 == '\0') {
                cVar3 = *(char *)(*plVar9 + 0x19);
                plVar8 = plVar9;
                plVar9 = (longlong *)*plVar9;
              }
            }
            else {
              cVar3 = *(char *)(plVar8[1] + 0x19);
              plVar2 = (longlong *)plVar8[1];
              plVar9 = plVar8;
              while ((plVar8 = plVar2, cVar3 == '\0' && (plVar9 == (longlong *)plVar8[2]))) {
                cVar3 = *(char *)(plVar8[1] + 0x19);
                plVar2 = (longlong *)plVar8[1];
                plVar9 = plVar8;
              }
            }
          }
          FUN_1806b8690(param_1 + 0x10,auStack_40);
        }
      } while (plVar8 != *(longlong **)(param_1 + 0x10));
    }
    FUN_1806b5700(param_1,param_2,param_3);
    LeaveCriticalSection(param_1 + 0x20);
    *(undefined1 *)(param_1 + 0x48) = 0;
  }
  return;
}

