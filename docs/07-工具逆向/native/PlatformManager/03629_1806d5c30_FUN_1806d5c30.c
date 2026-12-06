
longlong FUN_1806d5c30(longlong *param_1,undefined8 *param_2)

{
  longlong lVar1;
  undefined8 uVar2;
  char cVar3;
  longlong lVar4;
  undefined8 *puStackX_8;
  longlong lStackX_10;
  longlong lStackX_18;
  
  lVar1 = *param_1;
  lStackX_18 = lVar1;
  if (lVar1 != 0) {
    func_0x0001806e5a40(lVar1);
  }
  lVar4 = param_1[4];
  FUN_18059fa80(lVar4 + 0x58);
  puStackX_8 = *(undefined8 **)(lVar4 + 0x58);
  uVar2 = *(undefined8 *)(lVar4 + 0x68);
  *(undefined8 *)(lVar4 + 0x70) = uVar2;
  FUN_1806dfb20((undefined8 *)(lVar4 + 0x68),&lStackX_10,uVar2,0x10,&puStackX_8);
  *(undefined8 *)(lVar4 + 0x80) = 7;
  *(undefined8 *)(lVar4 + 0x88) = 8;
  lVar4 = param_1[4];
  FUN_18059fa80(lVar4 + 0x18);
  puStackX_8 = *(undefined8 **)(lVar4 + 0x18);
  uVar2 = *(undefined8 *)(lVar4 + 0x28);
  *(undefined8 *)(lVar4 + 0x30) = uVar2;
  FUN_1806dfb20((undefined8 *)(lVar4 + 0x28),&lStackX_10,uVar2,0x10,&puStackX_8);
  *(undefined8 *)(lVar4 + 0x40) = 7;
  *(undefined8 *)(lVar4 + 0x48) = 8;
  lVar4 = param_1[4];
  puStackX_8 = param_2;
  if (0xf < (ulonglong)param_2[3]) {
    puStackX_8 = (undefined8 *)*param_2;
  }
  FUN_1806e3900(lVar4 + 0x178,&lStackX_10,&puStackX_8);
  if (((lStackX_10 == *(longlong *)(lVar4 + 0x178)) ||
      (lVar4 = *(longlong *)(lStackX_10 + 0x18), lVar4 == 0)) &&
     ((param_1[3] == 0 || (lVar4 = FUN_1806d5c30(param_1[3],param_2), lVar4 == 0)))) {
    cVar3 = FUN_1806dc650(param_1,param_2);
    if (cVar3 != '\0') {
      lVar4 = param_1[4];
      if (0xf < (ulonglong)param_2[3]) {
        param_2 = (undefined8 *)*param_2;
      }
      puStackX_8 = param_2;
      FUN_1806e3900(lVar4 + 0x178,&lStackX_10,&puStackX_8);
      if ((lStackX_10 != *(longlong *)(lVar4 + 0x178)) &&
         (lVar4 = *(longlong *)(lStackX_10 + 0x18), lVar4 != 0)) goto code_r0x0001806d5dad;
    }
    lVar4 = 0;
  }
code_r0x0001806d5dad:
  if (lVar1 != 0) {
    func_0x0001806e5b40(lVar1);
  }
  return lVar4;
}

