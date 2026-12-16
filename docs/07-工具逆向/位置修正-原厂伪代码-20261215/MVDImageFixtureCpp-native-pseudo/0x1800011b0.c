// rea decompile_all
// name: FUN_1800011b0
// address: 0x1800011b0
// body: available
// range: 0x1800011b0-0x1800017f8 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800011b0(longlong param_1)

{
  uint uVar1;
  
  memset((void *)(param_1 + 0x18),0,0x100);
  uVar1 = *(uint *)(param_1 + 0x118);
  if ((0xfffffff < (int)uVar1) && ((int)uVar1 < 0x11000000)) {
    builtin_strncpy((char *)(param_1 + 0x18),"Algorith",8);
    builtin_strncpy((char *)(param_1 + 0x20),"m error.",8);
    return;
  }
  if ((0x7fffffff < uVar1) && (uVar1 < 0x80000500)) {
    builtin_strncpy((char *)(param_1 + 0x18),"Camera e",8);
    builtin_strncpy((char *)(param_1 + 0x20),"rror",4);
    *(char *)(param_1 + 0x24) = '.';
    return;
  }
  if ((int)uVar1 < -0x7feffdfe) {
    if (uVar1 == 0x80100201) {
      builtin_strncpy((char *)(param_1 + 0x18),"Unknown ",8);
      builtin_strncpy((char *)(param_1 + 0x20),"error on",8);
      builtin_strncpy((char *)(param_1 + 0x28)," algorit",8);
      builtin_strncpy((char *)(param_1 + 0x30),"hms.",4);
      return;
    }
    switch(uVar1) {
    case 0x80100001:
      builtin_strncpy((char *)(param_1 + 0x18),"Not supp",8);
      builtin_strncpy((char *)(param_1 + 0x20),"orted fu",8);
      builtin_strncpy((char *)(param_1 + 0x28),"ncti",4);
      ((char *)(param_1 + 0x2c))[0] = 'o';
      ((char *)(param_1 + 0x2c))[1] = 'n';
      *(char *)(param_1 + 0x2e) = '.';
      return;
    case 0x80100002:
      builtin_strncpy((char *)(param_1 + 0x18),"Beyond t",8);
      builtin_strncpy((char *)(param_1 + 0x20),"he limit",8);
      builtin_strncpy((char *)(param_1 + 0x28),"s of abi",8);
      builtin_strncpy((char *)(param_1 + 0x30),"lity",4);
      *(char *)(param_1 + 0x34) = '.';
      return;
    case 0x80100003:
      builtin_strncpy((char *)(param_1 + 0x18),"Function",8);
      builtin_strncpy((char *)(param_1 + 0x20)," call or",8);
      builtin_strncpy((char *)(param_1 + 0x28),"der is w",8);
      builtin_strncpy((char *)(param_1 + 0x30),"rong",4);
      *(char *)(param_1 + 0x34) = '.';
      return;
    case 0x80100004:
      builtin_strncpy((char *)(param_1 + 0x18),"Precondi",8);
      builtin_strncpy((char *)(param_1 + 0x20),"tion err",8);
      builtin_strncpy((char *)(param_1 + 0x28),"or for c",8);
      builtin_strncpy((char *)(param_1 + 0x30),"urrent p",8);
      builtin_strncpy((char *)(param_1 + 0x38),"rocessin",8);
      ((char *)(param_1 + 0x40))[0] = 'g';
      ((char *)(param_1 + 0x40))[1] = '.';
      return;
    case 0x80100005:
      builtin_strncpy((char *)(param_1 + 0x18),"Paramete",8);
      builtin_strncpy((char *)(param_1 + 0x20),"r out of",8);
      builtin_strncpy((char *)(param_1 + 0x28)," range l",8);
      builtin_strncpy((char *)(param_1 + 0x30),"imit",4);
      *(char *)(param_1 + 0x34) = '.';
      return;
    case 0x80100006:
      builtin_strncpy((char *)(param_1 + 0x18),"Illegal ",8);
      builtin_strncpy((char *)(param_1 + 0x20),"paramete",8);
      builtin_strncpy((char *)(param_1 + 0x28),"r. Such ",8);
      builtin_strncpy((char *)(param_1 + 0x30),"as a nul",8);
      builtin_strncpy((char *)(param_1 + 0x38),"l pointe",8);
      ((char *)(param_1 + 0x40))[0] = 'r';
      ((char *)(param_1 + 0x40))[1] = '.';
      return;
    case 0x80100007:
      builtin_strncpy((char *)(param_1 + 0x18),"Paramete",8);
      builtin_strncpy((char *)(param_1 + 0x20),"rs do no",8);
      builtin_strncpy((char *)(param_1 + 0x28),"t match ",8);
      builtin_strncpy((char *)(param_1 + 0x30),"each oth",8);
      ((char *)(param_1 + 0x38))[0] = 'e';
      ((char *)(param_1 + 0x38))[1] = 'r';
      *(char *)(param_1 + 0x3a) = '.';
      return;
    case 0x80100008:
      builtin_strncpy((char *)(param_1 + 0x18),"General ",8);
      builtin_strncpy((char *)(param_1 + 0x20),"paramete",8);
      builtin_strncpy((char *)(param_1 + 0x28),"r error.",8);
      return;
    case 0x80100009:
      builtin_strncpy((char *)(param_1 + 0x18),"Applying",8);
      builtin_strncpy((char *)(param_1 + 0x20)," resourc",8);
      builtin_strncpy((char *)(param_1 + 0x28),"e failed",8);
      *(char *)(param_1 + 0x30) = '.';
      return;
    case 0x8010000a:
      builtin_strncpy((char *)(param_1 + 0x18),"Out of m",8);
      builtin_strncpy((char *)(param_1 + 0x20),"emor",4);
      ((char *)(param_1 + 0x24))[0] = 'y';
      ((char *)(param_1 + 0x24))[1] = '.';
      return;
    case 0x8010000b:
      builtin_strncpy((char *)(param_1 + 0x18),"No Avali",8);
      builtin_strncpy((char *)(param_1 + 0x20),"able Buf",8);
      builtin_strncpy((char *)(param_1 + 0x28),"fer.",4);
      return;
    case 0x8010000c:
      builtin_strncpy((char *)(param_1 + 0x18),"Insuffic",8);
      builtin_strncpy((char *)(param_1 + 0x20),"ient mem",8);
      builtin_strncpy((char *)(param_1 + 0x28),"ory prep",8);
      builtin_strncpy((char *)(param_1 + 0x30),"ared",4);
      *(char *)(param_1 + 0x34) = '.';
      return;
    case 0x8010000d:
      builtin_strncpy((char *)(param_1 + 0x18),"Unsuppor",8);
      builtin_strncpy((char *)(param_1 + 0x20),"ted file",8);
      builtin_strncpy((char *)(param_1 + 0x28)," pat",4);
      ((char *)(param_1 + 0x2c))[0] = 'h';
      ((char *)(param_1 + 0x2c))[1] = '.';
      return;
    case 0x8010000e:
      builtin_strncpy((char *)(param_1 + 0x18),"Unsuppor",8);
      builtin_strncpy((char *)(param_1 + 0x20),"ted file",8);
      builtin_strncpy((char *)(param_1 + 0x28)," format.",8);
      return;
    case 0x8010000f:
      builtin_strncpy((char *)(param_1 + 0x18),"Corrupte",8);
      builtin_strncpy((char *)(param_1 + 0x20),"d fi",4);
      ((char *)(param_1 + 0x24))[0] = 'l';
      ((char *)(param_1 + 0x24))[1] = 'e';
      *(char *)(param_1 + 0x26) = '.';
      return;
    case 0x80100010:
      builtin_strncpy((char *)(param_1 + 0x18),"General ",8);
      builtin_strncpy((char *)(param_1 + 0x20),"file err",8);
      ((char *)(param_1 + 0x28))[0] = 'o';
      ((char *)(param_1 + 0x28))[1] = 'r';
      *(char *)(param_1 + 0x2a) = '.';
      return;
    case 0x80100011:
      *(undefined8 *)(param_1 + 0x18) = 0x2e61746164206f4e;
      return;
    case 0x80100012:
      builtin_strncpy((char *)(param_1 + 0x18),"Abnormal",8);
      builtin_strncpy((char *)(param_1 + 0x20)," ima",4);
      ((char *)(param_1 + 0x24))[0] = 'g';
      ((char *)(param_1 + 0x24))[1] = 'e';
      *(char *)(param_1 + 0x26) = '.';
      return;
    case 0x80100013:
      builtin_strncpy((char *)(param_1 + 0x18),"Version ",8);
      builtin_strncpy((char *)(param_1 + 0x20),"mismatch",8);
      ((char *)(param_1 + 0x28))[0] = 'e';
      ((char *)(param_1 + 0x28))[1] = 's';
      *(char *)(param_1 + 0x2a) = '.';
      return;
    case 0x80100014:
      builtin_strncpy((char *)(param_1 + 0x18),"Load lib",8);
      builtin_strncpy((char *)(param_1 + 0x20),"rary fai",8);
      builtin_strncpy((char *)(param_1 + 0x28),"led.",4);
      return;
    case 0x80100015:
      builtin_strncpy((char *)(param_1 + 0x18),"Wrong wi",8);
      builtin_strncpy((char *)(param_1 + 0x20),"th runni",8);
      builtin_strncpy((char *)(param_1 + 0x28),"ng envir",8);
      builtin_strncpy((char *)(param_1 + 0x30),"onme",4);
      ((char *)(param_1 + 0x34))[0] = 'n';
      ((char *)(param_1 + 0x34))[1] = 't';
      *(char *)(param_1 + 0x36) = '.';
      return;
    case 0x80100016:
      builtin_strncpy((char *)(param_1 + 0x18),"No avail",8);
      builtin_strncpy((char *)(param_1 + 0x20),"able dev",8);
      builtin_strncpy((char *)(param_1 + 0x28),"ice.",4);
      return;
    }
  }
  else if (uVar1 == 0x80100202) {
    builtin_strncpy((char *)(param_1 + 0x18),"Wrong co",8);
    builtin_strncpy((char *)(param_1 + 0x20),"nfigurat",8);
    builtin_strncpy((char *)(param_1 + 0x28),"ion.",4);
    return;
  }
  builtin_strncpy((char *)(param_1 + 0x18),"Undefine",8);
  builtin_strncpy((char *)(param_1 + 0x20),"d applic",8);
  builtin_strncpy((char *)(param_1 + 0x28),"ation er",8);
  builtin_strncpy((char *)(param_1 + 0x30),"ror.",4);
  return;
}

