// rea decompile_all
// name: FUN_180029180
// address: 0x180029180
// body: available
// range: 0x180029180-0x1800295a3 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB GlobalVariableModule.pdb (GUID fca5b30c-743b-46d4-9682-a17540169f7d, age (hex) 2, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined4 FUN_180029180(undefined8 param_1,undefined8 *param_2)

{
  byte bVar1;
  uint uVar2;
  longlong lVar3;
  byte *pbVar4;
  undefined1 auStack_e8 [32];
  ulonglong local_c8;
  longlong local_c0;
  undefined4 local_b8;
  longlong local_b0;
  undefined8 local_a8;
  longlong local_a0;
  __uint64 local_98;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_90;
  ulonglong local_88;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> *local_80;
  undefined8 local_78;
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_70 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_50 [32];
  _String_alloc<0,std::_String_base_types<char,std::allocator<char>_>_> local_30 [32];
  ulonglong local_10;
  
  local_78 = 0xfffffffffffffffe;
  local_10 = DAT_180067000 ^ (ulonglong)auStack_e8;
  basic_string<>(local_70,"");
  lVar3 = FUN_180009510(param_2);
  pbVar4 = (byte *)(lVar3 + 0x129);
  lVar3 = (longlong)&DAT_180057ad4 - (longlong)pbVar4;
  do {
    bVar1 = *pbVar4;
    if (bVar1 != pbVar4[lVar3]) {
      uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
      goto LAB_1800291f3;
    }
    pbVar4 = pbVar4 + 1;
  } while (bVar1 != 0);
  uVar2 = 0;
LAB_1800291f3:
  if (uVar2 == 0) {
    lVar3 = FUN_180009510(param_2);
    if ((*(longlong *)(lVar3 + 0x458) != 0) &&
       (lVar3 = FUN_180009510(param_2), *(int *)(lVar3 + 0x450) != 0)) {
      FUN_180009510(param_2);
      local_80 = FUN_18001b450(local_50);
      FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70,
                    (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_80);
      ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_50);
    }
  }
  else {
    lVar3 = FUN_180009510(param_2);
    pbVar4 = (byte *)(lVar3 + 0x129);
    lVar3 = (longlong)"float" - (longlong)pbVar4;
    do {
      bVar1 = *pbVar4;
      if (bVar1 != pbVar4[lVar3]) {
        uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
        goto LAB_1800292b0;
      }
      pbVar4 = pbVar4 + 1;
    } while (bVar1 != 0);
    uVar2 = 0;
LAB_1800292b0:
    if (uVar2 == 0) {
      lVar3 = FUN_180009510(param_2);
      if ((*(longlong *)(lVar3 + 0x460) != 0) &&
         (lVar3 = FUN_180009510(param_2), *(int *)(lVar3 + 0x450) != 0)) {
        lVar3 = FUN_180009510(param_2);
        local_90 = FUN_18001b650(local_30,**(float **)(lVar3 + 0x460));
        FUN_180003b30((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70,
                      (basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_90);
        ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_30)
        ;
      }
    }
    else {
      lVar3 = FUN_180009510(param_2);
      pbVar4 = (byte *)(lVar3 + 0x129);
      lVar3 = (longlong)"string" - (longlong)pbVar4;
      do {
        bVar1 = *pbVar4;
        if (bVar1 != pbVar4[lVar3]) {
          uVar2 = -(uint)(bVar1 < pbVar4[lVar3]) | 1;
          goto LAB_18002936f;
        }
        pbVar4 = pbVar4 + 1;
      } while (bVar1 != 0);
      uVar2 = 0;
LAB_18002936f:
      if ((((uVar2 == 0) && (lVar3 = FUN_180009510(param_2), *(longlong *)(lVar3 + 0x468) != 0)) &&
          (lVar3 = FUN_180009510(param_2), *(int *)(lVar3 + 0x450) != 0)) &&
         (lVar3 = FUN_180009510(param_2), **(longlong **)(lVar3 + 0x468) != 0)) {
        lVar3 = FUN_180009510(param_2);
        local_98 = (__uint64)*(uint *)(*(longlong *)(lVar3 + 0x468) + 8);
        lVar3 = FUN_180009510(param_2);
        std::basic_string<char,std::char_traits<char>,std::allocator<char>_>::assign
                  ((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70,
                   (char *)**(undefined8 **)(lVar3 + 0x468),local_98);
      }
    }
  }
  lVar3 = FUN_180009510(param_2);
  if (*(int *)(lVar3 + 0x450) == 0) {
    lVar3 = FUN_180009510(param_2);
    FUN_180003c40((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70,
                  (char *)(lVar3 + 0x139));
  }
  local_c8 = 0;
  while (lVar3 = FUN_180009510(param_2), local_c8 < (ulonglong)(longlong)*(int *)(lVar3 + 0x43c)) {
    lVar3 = FUN_180009510(param_2);
    local_b0 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_c8 * 0x94;
    local_c0 = -1;
    do {
      local_c0 = local_c0 + 1;
    } while (*(char *)(local_b0 + local_c0) != '\0');
    if (local_c0 != 0) {
      local_88 = FUN_180003ee0((longlong)local_70);
      local_a8 = FUN_180003ec0((_String_val<std::_Simple_types<char>_> *)local_70);
      lVar3 = FUN_180009510(param_2);
      local_a0 = *(longlong *)(lVar3 + 0x440) + 0x14 + local_c8 * 0x94;
      lVar3 = FUN_180009510(param_2);
      VM_M_SetBinayData(*(undefined4 *)(*(longlong *)(lVar3 + 0x440) + local_c8 * 0x94),local_a0,
                        local_a8,local_88 & 0xffffffff);
    }
    local_c8 = local_c8 + 1;
  }
  local_b8 = 0;
  ~basic_string<>((basic_string<char,std::char_traits<char>,std::allocator<char>_> *)local_70);
  FUN_180016480((longlong)param_2);
  return local_b8;
}

