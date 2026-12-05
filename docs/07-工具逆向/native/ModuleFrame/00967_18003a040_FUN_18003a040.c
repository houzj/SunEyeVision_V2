
undefined8 *
FUN_18003a040(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             void *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  ushort *puVar4;
  ushort *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  char cVar8;
  undefined1 local_res8 [8];
  
  puVar3 = (undefined8 *)*param_1;
  cVar8 = '\x01';
  puVar7 = puVar3;
  if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
    puVar6 = (undefined8 *)puVar3[1];
    do {
      puVar7 = puVar6;
      puVar4 = (ushort *)puVar7[4];
      for (puVar5 = (ushort *)*param_4; puVar5 != (ushort *)param_4[1]; puVar5 = puVar5 + 1) {
        if (puVar4 == (ushort *)puVar7[5]) {
          if (puVar5 != (ushort *)param_4[1]) goto LAB_18003a0dd;
          break;
        }
        if (*puVar5 < *puVar4) goto LAB_18003a0d5;
        if (*puVar4 < *puVar5) goto LAB_18003a0dd;
        puVar4 = puVar4 + 1;
      }
      if (puVar4 == (ushort *)puVar7[5]) {
LAB_18003a0dd:
        cVar8 = '\0';
        puVar6 = (undefined8 *)puVar7[2];
      }
      else {
LAB_18003a0d5:
        cVar8 = '\x01';
        puVar6 = (undefined8 *)*puVar7;
      }
    } while (*(char *)((longlong)puVar6 + 0x19) == '\0');
  }
  puVar6 = puVar7;
  if (cVar8 != '\0') {
    if (puVar7 == (undefined8 *)*puVar3) {
      puVar3 = (undefined8 *)FUN_180039b50(param_1,local_res8,1,puVar7);
      *param_2 = *puVar3;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar7 + 0x19) == '\0') {
      puVar6 = (undefined8 *)*puVar7;
      if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
        cVar1 = *(char *)((longlong)puVar6[2] + 0x19);
        puVar3 = (undefined8 *)puVar6[2];
        while (cVar1 == '\0') {
          cVar1 = *(char *)((longlong)puVar3[2] + 0x19);
          puVar6 = puVar3;
          puVar3 = (undefined8 *)puVar3[2];
        }
      }
      else {
        cVar1 = *(char *)((longlong)puVar7[1] + 0x19);
        puVar3 = (undefined8 *)puVar7[1];
        puVar6 = puVar7;
        while ((puVar2 = puVar3, cVar1 == '\0' && (puVar6 == (undefined8 *)*puVar2))) {
          cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
          puVar3 = (undefined8 *)puVar2[1];
          puVar6 = puVar2;
        }
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          puVar6 = puVar2;
        }
      }
    }
    else {
      puVar6 = (undefined8 *)puVar7[2];
    }
  }
  puVar4 = (ushort *)*param_4;
  puVar5 = (ushort *)puVar6[4];
  do {
    if (puVar5 == (ushort *)puVar6[5]) {
LAB_18003a1cd:
      if (puVar4 == (ushort *)param_4[1]) {
LAB_18003a202:
        if (*(void **)((longlong)param_5 + 0x20) != (void *)0x0) {
          operator_delete(*(void **)((longlong)param_5 + 0x20));
          *(undefined8 *)((longlong)param_5 + 0x20) = 0;
          *(undefined8 *)((longlong)param_5 + 0x28) = 0;
          *(undefined8 *)((longlong)param_5 + 0x30) = 0;
        }
        operator_delete(param_5);
        *param_2 = puVar6;
        *(undefined1 *)(param_2 + 1) = 0;
      }
      else {
LAB_18003a1d2:
        puVar3 = (undefined8 *)FUN_180039b50(param_1,local_res8,cVar8,puVar7);
        *param_2 = *puVar3;
        *(undefined1 *)(param_2 + 1) = 1;
      }
      return param_2;
    }
    if (puVar4 == (ushort *)param_4[1]) {
      if (puVar5 != (ushort *)puVar6[5]) goto LAB_18003a202;
      goto LAB_18003a1cd;
    }
    if (*puVar5 < *puVar4) goto LAB_18003a1d2;
    if (*puVar4 < *puVar5) goto LAB_18003a202;
    puVar5 = puVar5 + 1;
    puVar4 = puVar4 + 1;
  } while( true );
}

