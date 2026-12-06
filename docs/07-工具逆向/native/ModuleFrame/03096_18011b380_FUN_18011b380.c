
longlong FUN_18011b380(undefined8 param_1)

{
  undefined8 uVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined1 local_38 [24];
  undefined1 local_20 [32];
  
  uVar1 = FUN_180081e10(param_1,local_38);
  plVar2 = (longlong *)FUN_180081ff0(uVar1,local_20);
  lVar3 = 0;
  if ((longlong *)*plVar2 != (longlong *)0x0) {
    lVar3 = *(longlong *)*plVar2;
  }
  return *(longlong *)
          (*(longlong *)(lVar3 + 8) +
          ((ulonglong)plVar2[2] >> 2 & *(longlong *)(lVar3 + 0x10) - 1U) * 8) +
         (ulonglong)((uint)plVar2[2] & 3) * 4;
}

