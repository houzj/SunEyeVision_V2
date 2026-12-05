
longlong FUN_1806d5870(longlong *param_1,undefined8 param_2,undefined4 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  char cVar3;
  longlong lVar4;
  undefined8 uStackX_8;
  undefined8 uStackX_10;
  undefined1 auStack_20 [8];
  
  lVar1 = *param_1;
  uStackX_10 = param_2;
  if (lVar1 != 0) {
    func_0x0001806e5a40(lVar1);
  }
  lVar4 = param_1[4];
  FUN_18059fa80(lVar4 + 0x58);
  uStackX_8 = *(undefined8 *)(lVar4 + 0x58);
  uVar2 = *(undefined8 *)(lVar4 + 0x68);
  *(undefined8 *)(lVar4 + 0x70) = uVar2;
  FUN_1806dfb20((undefined8 *)(lVar4 + 0x68),auStack_20,uVar2,0x10,&uStackX_8);
  *(undefined8 *)(lVar4 + 0x80) = 7;
  *(undefined8 *)(lVar4 + 0x88) = 8;
  lVar4 = param_1[4];
  FUN_18059fa80(lVar4 + 0x18);
  uStackX_8 = *(undefined8 *)(lVar4 + 0x18);
  uVar2 = *(undefined8 *)(lVar4 + 0x28);
  *(undefined8 *)(lVar4 + 0x30) = uVar2;
  FUN_1806dfb20((undefined8 *)(lVar4 + 0x28),auStack_20,uVar2,0x10,&uStackX_8);
  *(undefined8 *)(lVar4 + 0x40) = 7;
  *(undefined8 *)(lVar4 + 0x48) = 8;
  lVar4 = func_0x0001806d57b0(param_1[4],uStackX_10,param_3);
  if (lVar4 == 0) {
    if (param_1[3] != 0) {
      lVar4 = FUN_1806d5870(param_1[3],uStackX_10,param_3);
      if (lVar4 != 0) goto code_r0x0001806d59a9;
    }
    uVar2 = uStackX_10;
    cVar3 = FUN_1806dc560(param_1,uStackX_10,param_3);
    if (cVar3 != '\0') {
      lVar4 = func_0x0001806d57b0(param_1[4],uVar2,param_3);
      if (lVar4 != 0) goto code_r0x0001806d59a9;
    }
    lVar4 = 0;
  }
code_r0x0001806d59a9:
  if (lVar1 != 0) {
    func_0x0001806e5b40(lVar1);
  }
  return lVar4;
}

