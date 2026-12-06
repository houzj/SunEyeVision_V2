
undefined8 FUN_1800b9530(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  char cVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined8 *puVar6;
  
  if (*(undefined8 **)(param_1 + 0x148) != (undefined8 *)0x0) {
    lVar5 = 0xc22;
    puVar1 = *(undefined8 **)(param_1 + 0x148);
    do {
      puVar6 = param_2;
      puVar3 = puVar1;
      uVar4 = puVar3[1];
      *puVar6 = *puVar3;
      puVar6[1] = uVar4;
      uVar4 = puVar3[3];
      puVar6[2] = puVar3[2];
      puVar6[3] = uVar4;
      uVar4 = puVar3[5];
      puVar6[4] = puVar3[4];
      puVar6[5] = uVar4;
      uVar4 = puVar3[7];
      puVar6[6] = puVar3[6];
      puVar6[7] = uVar4;
      uVar4 = puVar3[9];
      puVar6[8] = puVar3[8];
      puVar6[9] = uVar4;
      uVar4 = puVar3[0xb];
      puVar6[10] = puVar3[10];
      puVar6[0xb] = uVar4;
      uVar4 = puVar3[0xd];
      puVar6[0xc] = puVar3[0xc];
      puVar6[0xd] = uVar4;
      uVar4 = puVar3[0xf];
      puVar6[0xe] = puVar3[0xe];
      puVar6[0xf] = uVar4;
      lVar5 = lVar5 + -1;
      puVar1 = puVar3 + 0x10;
      param_2 = puVar6 + 0x10;
    } while (lVar5 != 0);
    uVar4 = puVar3[0x11];
    puVar6[0x10] = puVar3[0x10];
    puVar6[0x11] = uVar4;
    puVar6[0x12] = puVar3[0x12];
    return 0;
  }
  cVar2 = FUN_18001dbc0(4);
  if (cVar2 != '\0') {
    uVar4 = FUN_18001db50();
    FUN_180015b40(uVar4,4,"[%s@%d] Module[%d] ModuleDataCache is null",
                  "CModuleNode::GetModuleDataCache",0x108,*(undefined4 *)(param_1 + 0x2c));
  }
  return 0;
}

