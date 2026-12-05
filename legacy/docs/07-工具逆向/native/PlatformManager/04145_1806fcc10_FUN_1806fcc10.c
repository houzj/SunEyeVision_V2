
void FUN_1806fcc10(longlong *param_1,longlong *param_2)

{
  undefined8 *puVar1;
  undefined4 uVar2;
  undefined4 uVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_38 [48];
  
  puVar1 = (undefined8 *)*param_2;
  uVar5 = (**(code **)(*param_1 + 0x78))();
  puVar6 = (undefined8 *)FUN_1806feec0(uVar5,auStack_38);
  uVar5 = puVar6[1];
  *puVar1 = *puVar6;
  puVar1[1] = uVar5;
  uVar2 = *(undefined4 *)((longlong)puVar6 + 0x14);
  uVar3 = *(undefined4 *)(puVar6 + 3);
  uVar4 = *(undefined4 *)((longlong)puVar6 + 0x1c);
  *(undefined4 *)(puVar1 + 2) = *(undefined4 *)(puVar6 + 2);
  *(undefined4 *)((longlong)puVar1 + 0x14) = uVar2;
  *(undefined4 *)(puVar1 + 3) = uVar3;
  *(undefined4 *)((longlong)puVar1 + 0x1c) = uVar4;
  uVar2 = *(undefined4 *)((longlong)puVar6 + 0x24);
  uVar3 = *(undefined4 *)(puVar6 + 5);
  uVar4 = *(undefined4 *)((longlong)puVar6 + 0x2c);
  *(undefined4 *)(puVar1 + 4) = *(undefined4 *)(puVar6 + 4);
  *(undefined4 *)((longlong)puVar1 + 0x24) = uVar2;
  *(undefined4 *)(puVar1 + 5) = uVar3;
  *(undefined4 *)((longlong)puVar1 + 0x2c) = uVar4;
                    /* WARNING: Could not recover jumptable at 0x0001806fcc69. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  (**(code **)(*param_1 + 0x88))(param_1,param_2);
  return;
}

