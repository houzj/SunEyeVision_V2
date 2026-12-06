
void FUN_18069a8e0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  longlong lVar9;
  
  lVar1 = param_1 + 8;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  puVar3 = *(undefined8 **)(param_1 + 0x30);
  puVar4 = (undefined8 *)*puVar3;
  do {
    if (puVar4 == puVar3) {
code_r0x00018069a9ee:
      if (lVar1 != 0) {
        LeaveCriticalSection(lVar1);
      }
      return;
    }
    plVar5 = (longlong *)puVar4[5];
    if ((plVar5 != (longlong *)0x0) && ((char)plVar5[0x3a] != '\0')) {
      (**(code **)(*plVar5 + 0x58))();
      lVar6 = *param_2;
      lVar9 = FUN_1805a2b50();
      if (param_2[1] == 0xaaaaaaaaaaaaaa9) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        goto code_r0x00018069a9ee;
      }
      param_2[1] = param_2[1] + 1;
      *(longlong *)(lVar6 + 8) = lVar9;
      **(longlong **)(lVar9 + 8) = lVar9;
    }
    if (*(char *)((longlong)puVar4 + 0x19) == '\0') {
      puVar7 = (undefined8 *)puVar4[2];
      if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
        cVar2 = *(char *)((longlong)*puVar7 + 0x19);
        puVar4 = puVar7;
        puVar7 = (undefined8 *)*puVar7;
        while (cVar2 == '\0') {
          cVar2 = *(char *)((longlong)*puVar7 + 0x19);
          puVar4 = puVar7;
          puVar7 = (undefined8 *)*puVar7;
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar8 = (undefined8 *)puVar4[1];
        puVar7 = puVar4;
        while ((puVar4 = puVar8, cVar2 == '\0' && (puVar7 == (undefined8 *)puVar4[2]))) {
          cVar2 = *(char *)((longlong)puVar4[1] + 0x19);
          puVar8 = (undefined8 *)puVar4[1];
          puVar7 = puVar4;
        }
      }
    }
  } while( true );
}

