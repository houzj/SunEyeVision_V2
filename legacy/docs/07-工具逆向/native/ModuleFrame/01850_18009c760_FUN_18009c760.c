
int FUN_18009c760(longlong param_1,longlong *param_2)

{
  char cVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  int iVar10;
  
  plVar2 = *(longlong **)(param_1 + 8);
  iVar10 = 8;
  plVar9 = (longlong *)*plVar2;
  if (plVar9 != plVar2) {
    puVar3 = (undefined8 *)*param_2;
    do {
      if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar3[1];
        puVar8 = puVar3;
        do {
          if (*(int *)((longlong)puVar6 + 0x1c) < (int)plVar9[4]) {
            puVar7 = (undefined8 *)puVar6[2];
          }
          else {
            puVar7 = (undefined8 *)*puVar6;
            puVar8 = puVar6;
          }
          puVar6 = puVar7;
        } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
        if ((puVar8 != puVar3) && (*(int *)((longlong)puVar8 + 0x1c) <= (int)plVar9[4])) {
          iVar10 = iVar10 + 8;
          puVar6 = *(undefined8 **)plVar9[5];
          while (puVar6 != (undefined8 *)plVar9[5]) {
            for (puVar8 = (undefined8 *)**(undefined8 **)puVar6[9];
                puVar8 != *(undefined8 **)puVar6[9]; puVar8 = (undefined8 *)*puVar8) {
              iVar10 = iVar10 + 0x194;
            }
            if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
              puVar8 = (undefined8 *)puVar6[2];
              if (*(char *)((longlong)puVar8 + 0x19) == '\0') {
                cVar1 = *(char *)((longlong)*puVar8 + 0x19);
                puVar6 = puVar8;
                puVar8 = (undefined8 *)*puVar8;
                while (cVar1 == '\0') {
                  cVar1 = *(char *)((longlong)*puVar8 + 0x19);
                  puVar6 = puVar8;
                  puVar8 = (undefined8 *)*puVar8;
                }
              }
              else {
                cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
                puVar7 = (undefined8 *)puVar6[1];
                puVar8 = puVar6;
                while ((puVar6 = puVar7, cVar1 == '\0' && (puVar8 == (undefined8 *)puVar6[2]))) {
                  cVar1 = *(char *)((longlong)puVar6[1] + 0x19);
                  puVar7 = (undefined8 *)puVar6[1];
                  puVar8 = puVar6;
                }
              }
            }
          }
        }
      }
      if (*(char *)((longlong)plVar9 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar9[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar4 + 0x19);
          plVar9 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar4 + 0x19);
            plVar9 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar1 = *(char *)(plVar9[1] + 0x19);
          plVar5 = (longlong *)plVar9[1];
          plVar4 = plVar9;
          while ((plVar9 = plVar5, cVar1 == '\0' && (plVar4 == (longlong *)plVar9[2]))) {
            cVar1 = *(char *)(plVar9[1] + 0x19);
            plVar5 = (longlong *)plVar9[1];
            plVar4 = plVar9;
          }
        }
      }
    } while (plVar9 != plVar2);
  }
  return iVar10;
}

