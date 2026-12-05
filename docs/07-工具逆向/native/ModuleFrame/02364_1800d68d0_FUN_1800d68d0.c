
int * FUN_1800d68d0(longlong *param_1,int *param_2)

{
  uint uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  longlong lVar5;
  int *piVar6;
  undefined8 *puVar7;
  int *local_res8;
  
  puVar2 = (undefined8 *)*param_1;
  piVar6 = param_2;
  puVar7 = puVar2;
  if (*(char *)((longlong)puVar2[1] + 0x19) == '\0') {
    puVar3 = (undefined8 *)puVar2[1];
    do {
      uVar1 = *(uint *)(puVar3 + 4);
      piVar6 = (int *)(ulonglong)uVar1;
      if (((int)uVar1 < *param_2) ||
         (((int)uVar1 <= *param_2 && ((ulonglong)puVar3[5] < *(ulonglong *)(param_2 + 2))))) {
        puVar4 = (undefined8 *)puVar3[2];
      }
      else {
        puVar4 = (undefined8 *)*puVar3;
        puVar7 = puVar3;
      }
      puVar3 = puVar4;
    } while (*(char *)((longlong)puVar4 + 0x19) == '\0');
  }
  if (puVar7 != puVar2) {
    if ((*(int *)(puVar7 + 4) <= *param_2) &&
       ((*(int *)(puVar7 + 4) < *param_2 || ((ulonglong)puVar7[5] <= *(ulonglong *)(param_2 + 2)))))
    {
      return (int *)(puVar7 + 6);
    }
  }
  local_res8 = param_2;
  lVar5 = FUN_1800d7810(param_1,piVar6,&local_res8);
  FUN_1800d7850(param_1,&local_res8,puVar7,lVar5 + 0x20,lVar5);
  return local_res8 + 0xc;
}

