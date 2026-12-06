
longlong FUN_1800f9c80(longlong param_1)

{
  char cVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar2 = FUN_180007510(*(undefined8 *)(param_1 + 0x138));
  if (lVar2 == 0) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar3 = FUN_18001db50();
      FUN_180015b40(uVar3,4,"[%s@%d] alloc field result fail","CSingleModuleRst::NewFieldResult",
                    0x7a7);
    }
  }
  return lVar2;
}

