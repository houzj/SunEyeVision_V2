
void FUN_1801a9080(longlong *param_1,longlong *param_2,longlong *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined4 uVar6;
  
  puVar1 = (undefined8 *)*param_3;
  puVar2 = (undefined8 *)*param_2;
  uVar5 = puVar1[1];
  *puVar2 = *puVar1;
  puVar2[1] = uVar5;
  uVar6 = *(undefined4 *)((longlong)puVar1 + 0x14);
  uVar3 = *(undefined4 *)(puVar1 + 3);
  uVar4 = *(undefined4 *)((longlong)puVar1 + 0x1c);
  *(undefined4 *)(puVar2 + 2) = *(undefined4 *)(puVar1 + 2);
  *(undefined4 *)((longlong)puVar2 + 0x14) = uVar6;
  *(undefined4 *)(puVar2 + 3) = uVar3;
  *(undefined4 *)((longlong)puVar2 + 0x1c) = uVar4;
  uVar6 = *(undefined4 *)((longlong)puVar1 + 0x24);
  uVar3 = *(undefined4 *)(puVar1 + 5);
  uVar4 = *(undefined4 *)((longlong)puVar1 + 0x2c);
  *(undefined4 *)(puVar2 + 4) = *(undefined4 *)(puVar1 + 4);
  *(undefined4 *)((longlong)puVar2 + 0x24) = uVar6;
  *(undefined4 *)(puVar2 + 5) = uVar3;
  *(undefined4 *)((longlong)puVar2 + 0x2c) = uVar4;
  uVar6 = FUN_1801ae950(param_3 + 2);
  FUN_18016beb0(param_2 + 2,uVar6);
  *(int *)(param_2 + 5) = (int)param_3[5];
                    /* WARNING: Could not recover jumptable at 0x0001801a90e9. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x88))(param_1,param_2);
  return;
}

