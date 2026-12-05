
void FUN_180033a10(ulonglong *param_1,ulonglong param_2,undefined8 param_3,undefined8 param_4)

{
  ulonglong uVar1;
  ulonglong uVar2;
  undefined8 *puVar3;
  longlong lVar4;
  
  uVar1 = param_1[1];
  if ((param_2 < uVar1) && (uVar2 = *param_1, uVar2 <= param_2)) {
    if (uVar1 == param_1[2]) {
      FUN_180035c00(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    lVar4 = ((longlong)(param_2 - uVar2) / 0x70) * 0x70 + *param_1;
    puVar3 = (undefined8 *)param_1[1];
    if (puVar3 != (undefined8 *)0x0) {
      FUN_180039320(puVar3,lVar4);
      *puVar3 = YExcel::Workbook::BoundSheet::vftable;
      *(undefined4 *)(puVar3 + 10) = *(undefined4 *)(lVar4 + 0x50);
      *(undefined1 *)((longlong)puVar3 + 0x54) = *(undefined1 *)(lVar4 + 0x54);
      *(undefined1 *)((longlong)puVar3 + 0x55) = *(undefined1 *)(lVar4 + 0x55);
      FUN_180026770(puVar3 + 0xb,lVar4 + 0x58);
    }
  }
  else {
    if (uVar1 == param_1[2]) {
      FUN_180035c00(param_1,1,param_3,param_4,0xfffffffffffffffe);
    }
    puVar3 = (undefined8 *)param_1[1];
    if (puVar3 != (undefined8 *)0x0) {
      FUN_180039320(puVar3,param_2);
      *puVar3 = YExcel::Workbook::BoundSheet::vftable;
      *(undefined4 *)(puVar3 + 10) = *(undefined4 *)(param_2 + 0x50);
      *(undefined1 *)((longlong)puVar3 + 0x54) = *(undefined1 *)(param_2 + 0x54);
      *(undefined1 *)((longlong)puVar3 + 0x55) = *(undefined1 *)(param_2 + 0x55);
      FUN_180026770(puVar3 + 0xb,param_2 + 0x58);
    }
  }
  param_1[1] = param_1[1] + 0x70;
  return;
}

