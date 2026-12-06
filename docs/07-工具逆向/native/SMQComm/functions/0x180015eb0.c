// rea decompile_all
// name: FUN_180015eb0
// address: 0x180015eb0
// body: available
// range: 0x180015eb0-0x18001609c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 * FUN_180015eb0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 **ppuVar2;
  undefined8 **ppuVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  undefined1 auStack_88 [32];
  undefined8 *local_68;
  undefined4 local_60;
  void *local_58;
  undefined8 local_50;
  undefined8 *local_48;
  undefined8 *local_40;
  ulonglong local_38;
  
  local_50 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_88;
  *param_1 = spdlog::pattern_formatter::vftable;
  param_1[4] = 0xf;
  param_1[3] = 0;
  *(undefined1 *)(param_1 + 1) = 0;
  local_48 = param_1;
  local_40 = param_3;
  FUN_180006430(param_1 + 1,&DAT_18004759c,2);
  FUN_18001aad0(param_1 + 5,param_3);
  *(undefined4 *)(param_1 + 9) = 0;
  param_1[0xe] = 0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  param_1[0x11] = 0;
  *(undefined8 *)((longlong)param_1 + 0x4c) = 0;
  *(undefined8 *)((longlong)param_1 + 0x54) = 0;
  *(undefined8 *)((longlong)param_1 + 0x5c) = 0;
  *(undefined8 *)((longlong)param_1 + 100) = 0;
  *(undefined4 *)((longlong)param_1 + 0x6c) = 0;
  local_68 = (undefined8 *)0x0;
  local_60 = 0;
  puVar6 = (undefined8 *)FUN_18001d240(&local_58,&local_68);
  puVar1 = (undefined8 *)*puVar6;
  *puVar6 = 0;
  ppuVar2 = (undefined8 **)param_1[0x10];
  puVar6 = puVar1;
  local_68 = puVar1;
  if (&local_68 < ppuVar2) {
    ppuVar3 = (undefined8 **)param_1[0xf];
    if (ppuVar3 <= &local_68) {
      if (ppuVar2 == (undefined8 **)param_1[0x11]) {
        FUN_18001c2b0(param_1 + 0xf);
      }
      puVar1 = (undefined8 *)(param_1[0xf] + ((longlong)&local_68 - (longlong)ppuVar3 >> 3) * 8);
      puVar4 = (undefined8 *)param_1[0x10];
      if (puVar4 != (undefined8 *)0x0) {
        uVar5 = *puVar1;
        *puVar1 = 0;
        *puVar4 = uVar5;
        puVar6 = local_68;
      }
      goto LAB_180016002;
    }
  }
  if (ppuVar2 == (undefined8 **)param_1[0x11]) {
    FUN_18001c2b0(param_1 + 0xf);
  }
  if ((undefined8 *)param_1[0x10] != (undefined8 *)0x0) {
    puVar6 = (undefined8 *)0x0;
    *(undefined8 *)param_1[0x10] = puVar1;
  }
LAB_180016002:
  param_1[0x10] = param_1[0x10] + 8;
  if (puVar6 != (undefined8 *)0x0) {
    (**(code **)*puVar6)(puVar6,1);
  }
  if (local_58 != (void *)0x0) {
    *(undefined ***)((longlong)local_58 + 0x20) =
         fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
    if (*(void **)((longlong)local_58 + 0x28) != (void *)((longlong)local_58 + 0x40)) {
      operator_delete(*(void **)((longlong)local_58 + 0x28));
    }
    *(undefined ***)((longlong)local_58 + 0x20) = fmt::v5::internal::basic_buffer<char>::vftable;
    operator_delete(local_58);
  }
  if (0xf < (ulonglong)param_3[3]) {
    operator_delete((void *)*param_3);
  }
  param_3[3] = 0xf;
  param_3[2] = 0;
  *(undefined1 *)param_3 = 0;
  return param_1;
}

