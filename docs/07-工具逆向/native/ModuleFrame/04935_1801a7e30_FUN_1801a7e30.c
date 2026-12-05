
undefined8 *
FUN_1801a7e30(longlong *param_1,undefined8 *param_2,char param_3,undefined8 *param_4,
             undefined1 param_5)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  char cVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined1 local_res8 [8];
  undefined8 uVar7;
  
  uVar7 = 0xfffffffffffffffe;
  cVar3 = '\x01';
  puVar5 = (undefined8 *)((undefined8 *)*param_1)[1];
  puVar6 = (undefined8 *)*param_1;
  while (*(char *)((longlong)puVar5 + 0x19) == '\0') {
    if (param_3 == '\0') {
      cVar3 = FUN_1801a8a80(*param_4,puVar5[4]);
    }
    else {
      cVar3 = FUN_1801a8a80(puVar5[4],*param_4);
      cVar3 = cVar3 == '\0';
    }
    puVar6 = puVar5;
    if (cVar3 == '\0') {
      puVar5 = (undefined8 *)puVar5[2];
    }
    else {
      puVar5 = (undefined8 *)*puVar5;
    }
  }
  puVar5 = puVar6;
  if (cVar3 != '\0') {
    if (puVar6 == *(undefined8 **)*param_1) {
      puVar5 = (undefined8 *)FUN_1801a7b70(param_1,local_res8,1,puVar6,param_4,param_5,uVar7);
      *param_2 = *puVar5;
      *(undefined1 *)(param_2 + 1) = 1;
      return param_2;
    }
    if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
      puVar5 = (undefined8 *)*puVar6;
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        cVar4 = *(char *)((longlong)puVar5[2] + 0x19);
        puVar2 = (undefined8 *)puVar5[2];
        while (cVar4 == '\0') {
          cVar4 = *(char *)((longlong)puVar2[2] + 0x19);
          puVar5 = puVar2;
          puVar2 = (undefined8 *)puVar2[2];
        }
      }
      else {
        cVar4 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar2 = (undefined8 *)puVar6[1];
        puVar5 = puVar6;
        while ((puVar1 = puVar2, cVar4 == '\0' && (puVar5 == (undefined8 *)*puVar1))) {
          cVar4 = *(char *)((longlong)puVar1[1] + 0x19);
          puVar2 = (undefined8 *)puVar1[1];
          puVar5 = puVar1;
        }
        if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
          puVar5 = puVar1;
        }
      }
    }
    else {
      puVar5 = (undefined8 *)puVar6[2];
    }
  }
  cVar4 = FUN_1801a8a80(puVar5[4],*param_4);
  if (cVar4 == '\0') {
    *param_2 = puVar5;
    *(undefined1 *)(param_2 + 1) = 0;
  }
  else {
    puVar5 = (undefined8 *)FUN_1801a7b70(param_1,local_res8,cVar3,puVar6,param_4,param_5);
    *param_2 = *puVar5;
    *(undefined1 *)(param_2 + 1) = 1;
  }
  return param_2;
}

