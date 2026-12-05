
int FUN_1800078bc(undefined4 *param_1,undefined4 *param_2)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 uStackX_8;
  undefined8 uStackX_10;
  undefined8 *puStackX_18;
  undefined4 uVar5;
  
  param_1[1] = 0xffffffff;
  *(undefined4 **)(param_1 + 2) = param_2;
  uVar1 = *param_2;
  lVar3 = func_0x000180746094(0x42);
  if (lVar3 == 0) {
    return 0xd;
  }
  FUN_180016420(lVar3,uVar1);
  puStackX_18 = (undefined8 *)(param_1 + 6);
  puVar4 = &uStackX_10;
  iVar2 = FUN_180012f40(param_1 + 4,puStackX_18,param_1 + 8,param_1 + 10,puVar4,&uStackX_8,0);
  uVar5 = (undefined4)((ulonglong)puVar4 >> 0x20);
  if (iVar2 != 0) goto code_r0x00018000799b;
  puVar4 = (undefined8 *)FUN_180008c98();
  if (puVar4 == (undefined8 *)0x0) {
    iVar2 = 0xd;
code_r0x000180007959:
    FUN_180012fb4(*(undefined8 *)(param_1 + 4),*puStackX_18,*(undefined8 *)(param_1 + 8),
                  *(undefined8 *)(param_1 + 10),0);
  }
  else {
    iVar2 = FUN_180007294(uStackX_10,*(longlong *)(param_1 + 2) + 0x10);
    if (iVar2 != 0) goto code_r0x000180007959;
    iVar2 = FUN_180007294(uStackX_8,*(longlong *)(param_1 + 2) + 0x96);
    if (iVar2 != 0) goto code_r0x000180007959;
    iVar2 = FUN_180007294(*puVar4,*(longlong *)(param_1 + 2) + 0xd9);
    if (iVar2 != 0) goto code_r0x000180007959;
    iVar2 = FUN_180007294(puVar4[1],*(longlong *)(param_1 + 2) + 0x11c);
    if (iVar2 != 0) goto code_r0x000180007959;
    iVar2 = (*pcRam00000001808535c8)(puVar4[2],1);
    if (iVar2 != 0) goto code_r0x000180007959;
    iVar2 = (*pcRam0000000180853630)(*(undefined8 *)(param_1 + 10),lVar3,uVar1);
    if (iVar2 != 0) goto code_r0x000180007959;
    iVar2 = (*pcRam00000001808535e8)(*(undefined8 *)(param_1 + 10),uStackX_8);
    if (iVar2 != -1) {
      iVar2 = (*pcRam0000000180853670)(*(undefined8 *)(param_1 + 10),uStackX_8,0);
      if (iVar2 != 0) goto code_r0x000180007959;
    }
    iVar2 = FUN_180008778(*(undefined8 *)(param_1 + 10),puVar4,param_1 + 4,uStackX_10,
                          CONCAT44(uVar5,1));
    if (iVar2 != 0) goto code_r0x000180007959;
    *param_1 = 1;
  }
  FUN_180008ce4(puVar4);
  FUN_180012fb4(uStackX_10,uStackX_8,0);
code_r0x00018000799b:
  func_0x00018074608e(lVar3);
  return iVar2;
}

