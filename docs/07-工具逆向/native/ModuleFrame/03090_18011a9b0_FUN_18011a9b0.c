
undefined8 FUN_18011a9b0(longlong param_1,int param_2,int *param_3)

{
  char cVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *local_res18;
  
  if ((param_3 != (int *)0x0) && (param_2 != -1)) {
    memset(param_3,0,0x74);
    puVar2 = *(undefined8 **)(param_1 + 0xf0);
    cVar1 = *(char *)((longlong)puVar2[1] + 0x19);
    local_res18 = puVar2;
    puVar4 = (undefined8 *)puVar2[1];
    while (cVar1 == '\0') {
      if (*(int *)(puVar4 + 4) < param_2) {
        puVar3 = (undefined8 *)puVar4[2];
        puVar4 = local_res18;
      }
      else {
        puVar3 = (undefined8 *)*puVar4;
      }
      local_res18 = puVar4;
      puVar4 = puVar3;
      cVar1 = *(char *)((longlong)puVar3 + 0x19);
    }
    if ((local_res18 == puVar2) || (param_2 < *(int *)(local_res18 + 4))) {
      local_res18 = puVar2;
    }
    if (local_res18 != puVar2) {
      puVar2 = *(undefined8 **)local_res18[5];
      for (puVar4 = (undefined8 *)*puVar2; puVar4 != puVar2; puVar4 = (undefined8 *)*puVar4) {
        param_3[(longlong)*param_3 * 3 + 1] = *(int *)((longlong)puVar4 + 0x14);
        param_3[(longlong)*param_3 * 3 + 2] = *(int *)(puVar4 + 2);
        *param_3 = *param_3 + 1;
      }
    }
    return 0;
  }
  return 0xe0000001;
}

