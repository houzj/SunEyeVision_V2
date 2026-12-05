
void FUN_1801acaf0(longlong param_1,longlong param_2,longlong param_3)

{
  char cVar1;
  undefined8 *_Memory;
  longlong lVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  undefined1 local_res8 [8];
  undefined1 local_28 [32];
  
  _Memory = *(undefined8 **)(param_2 + param_3 * 8);
  plVar6 = *(longlong **)*_Memory;
  do {
    lVar2 = plVar6[4];
    lVar5 = FUN_1801a8c00(param_1,lVar2);
    FUN_1801ab0c0(param_1,local_28,
                  *(longlong *)(param_1 + 0x10) + lVar5 & *(longlong *)(param_1 + 8) - 1U,lVar2);
    if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
      plVar3 = (longlong *)plVar6[2];
      if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
        cVar1 = *(char *)(*plVar3 + 0x19);
        plVar6 = plVar3;
        plVar3 = (longlong *)*plVar3;
        while (cVar1 == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar6 = plVar3;
          plVar3 = (longlong *)*plVar3;
        }
      }
      else {
        cVar1 = *(char *)(plVar6[1] + 0x19);
        plVar4 = (longlong *)plVar6[1];
        plVar3 = plVar6;
        while ((plVar6 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar6[2]))) {
          cVar1 = *(char *)(plVar6[1] + 0x19);
          plVar4 = (longlong *)plVar6[1];
          plVar3 = plVar6;
        }
      }
    }
  } while (plVar6 != (longlong *)*_Memory);
  lVar2 = *(longlong *)(param_1 + 0x28);
  FUN_1801add90(_Memory,local_res8,*(undefined8 *)*_Memory,(undefined8 *)*_Memory);
  if (_Memory[2] == 0) {
    free((void *)*_Memory);
  }
  if (lVar2 == 0) {
    free(_Memory);
  }
  return;
}

