
void FUN_1801ad8a0(undefined8 *param_1)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong *plVar6;
  longlong *plVar7;
  ulonglong uVar8;
  undefined8 *_Memory;
  undefined4 local_48 [2];
  undefined8 local_40;
  undefined1 local_38 [16];
  
  local_40 = 0xfffffffffffffffe;
  uVar8 = 0;
  local_48[0] = 0;
  if (param_1[1] != 0) {
    do {
      lVar2 = param_1[4];
      _Memory = *(undefined8 **)(lVar2 + uVar8 * 8);
      if (_Memory != (undefined8 *)0x0) {
        if (_Memory == *(undefined8 **)(lVar2 + (uVar8 ^ 1) * 8)) {
          if ((_Memory != (undefined8 *)0x0) &&
             (_Memory == *(undefined8 **)(lVar2 + (uVar8 ^ 1) * 8))) {
            *(undefined8 *)(lVar2 + 8 + uVar8 * 8) = 0;
            *(undefined8 *)(param_1[4] + uVar8 * 8) = 0;
            plVar7 = *(longlong **)*_Memory;
            do {
              puVar3 = (undefined8 *)plVar7[4];
              if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
                plVar5 = (longlong *)plVar7[2];
                if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
                  cVar1 = *(char *)(*plVar5 + 0x19);
                  plVar7 = plVar5;
                  plVar5 = (longlong *)*plVar5;
                  while (cVar1 == '\0') {
                    cVar1 = *(char *)(*plVar5 + 0x19);
                    plVar7 = plVar5;
                    plVar5 = (longlong *)*plVar5;
                  }
                }
                else {
                  cVar1 = *(char *)(plVar7[1] + 0x19);
                  plVar6 = (longlong *)plVar7[1];
                  plVar5 = plVar7;
                  while ((plVar7 = plVar6, cVar1 == '\0' && (plVar5 == (longlong *)plVar7[2]))) {
                    cVar1 = *(char *)(plVar7[1] + 0x19);
                    plVar6 = (longlong *)plVar7[1];
                    plVar5 = plVar7;
                  }
                }
              }
              FUN_1801ade70(_Memory,local_48);
              if ((*(int *)(puVar3 + 1) == 9) &&
                 (puVar4 = (undefined8 *)*puVar3, puVar4 != (undefined8 *)0x0)) {
                if (0xf < (ulonglong)puVar4[3]) {
                  operator_delete((void *)*puVar4);
                }
                puVar4[3] = 0xf;
                puVar4[2] = 0;
                *(undefined1 *)puVar4 = 0;
                operator_delete(puVar4);
              }
              if (param_1[5] == 0) {
                free(puVar3);
              }
            } while (plVar7 != (longlong *)*_Memory);
            lVar2 = param_1[5];
            FUN_1801add90(_Memory,local_38,*(undefined8 *)*_Memory,(undefined8 *)*_Memory);
            if (_Memory[2] == 0) {
              free((void *)*_Memory);
            }
            if (lVar2 == 0) {
              free(_Memory);
            }
            uVar8 = uVar8 + 1;
          }
        }
        else {
          *(undefined8 *)(lVar2 + uVar8 * 8) = 0;
          do {
            puVar3 = (undefined8 *)_Memory[3];
            if ((*(int *)(_Memory + 1) == 9) &&
               (puVar4 = (undefined8 *)*_Memory, puVar4 != (undefined8 *)0x0)) {
              if (0xf < (ulonglong)puVar4[3]) {
                operator_delete((void *)*puVar4);
              }
              puVar4[3] = 0xf;
              puVar4[2] = 0;
              *(undefined1 *)puVar4 = 0;
              operator_delete(puVar4);
            }
            if (param_1[5] == 0) {
              free(_Memory);
            }
            _Memory = puVar3;
          } while (puVar3 != (undefined8 *)0x0);
        }
      }
      uVar8 = uVar8 + 1;
    } while (uVar8 < (ulonglong)param_1[1]);
  }
  *param_1 = 0;
  param_1[3] = param_1[1];
  return;
}

