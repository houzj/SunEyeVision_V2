
undefined8 *
FUN_180039e20(longlong *param_1,undefined8 *param_2,undefined8 param_3,undefined8 *param_4,
             void *param_5)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char *pcVar4;
  char *pcVar5;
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
      pcVar4 = (char *)puVar7[4];
      for (pcVar5 = (char *)*param_4; pcVar5 != (char *)param_4[1]; pcVar5 = pcVar5 + 1) {
        if (pcVar4 == (char *)puVar7[5]) {
          if (pcVar5 != (char *)param_4[1]) goto LAB_180039eb9;
          break;
        }
        if (*pcVar5 < *pcVar4) goto LAB_180039eb1;
        if (*pcVar4 < *pcVar5) goto LAB_180039eb9;
        pcVar4 = pcVar4 + 1;
      }
      if (pcVar4 == (char *)puVar7[5]) {
LAB_180039eb9:
        cVar8 = '\0';
        puVar6 = (undefined8 *)puVar7[2];
      }
      else {
LAB_180039eb1:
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
  pcVar4 = (char *)*param_4;
  pcVar5 = (char *)puVar6[4];
  do {
    if (pcVar5 == (char *)puVar6[5]) {
LAB_180039fa9:
      if (pcVar4 == (char *)param_4[1]) {
LAB_180039fde:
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
LAB_180039fae:
        puVar3 = (undefined8 *)FUN_180039b50(param_1,local_res8,cVar8,puVar7);
        *param_2 = *puVar3;
        *(undefined1 *)(param_2 + 1) = 1;
      }
      return param_2;
    }
    if (pcVar4 == (char *)param_4[1]) {
      if (pcVar5 != (char *)puVar6[5]) goto LAB_180039fde;
      goto LAB_180039fa9;
    }
    if (*pcVar5 < *pcVar4) goto LAB_180039fae;
    if (*pcVar4 < *pcVar5) goto LAB_180039fde;
    pcVar5 = pcVar5 + 1;
    pcVar4 = pcVar4 + 1;
  } while( true );
}

